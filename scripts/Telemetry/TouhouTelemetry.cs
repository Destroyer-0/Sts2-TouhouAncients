using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace TouhouAncients.Scripts.Telemetry;

internal sealed class TouhouTelemetry(string directory, string modVersion, string gameVersion,
    HttpMessageHandler? testHandler = null)
{
    internal const string ModId = "TouhouAncients";
    private const string Endpoint = "https://sts2-telemetry-proxy.touhousts2mod.workers.dev/batch/";
    private readonly Lazy<HttpClient> _http = new(() => new HttpClient(testHandler ?? new HttpClientHandler
    {
        AllowAutoRedirect = false, UseCookies = false
    }) { Timeout = TimeSpan.FromSeconds(5) });

    private CancellationTokenSource? _consent;
    private TelemetryRunData? _run;
    private string _slot = "";
    private Task _tail = Task.CompletedTask;
    internal bool Enabled => _consent != null;

    internal void SetConsent(bool enabled)
    {
        if (enabled == Enabled) return;
        if (enabled)
        {
            _consent = new();
            return;
        }
        var revoked = _consent!;
        _consent = null;
        _ = revoked.CancelAsync();
        Enqueue(() =>
        {
            _run = null;
            foreach (string slot in new[] { "solo.json", "multi.json", "solo.json.tmp", "multi.json.tmp" })
                File.Delete(Path.Combine(directory, slot));
            return Task.CompletedTask;
        });
    }

    // 游戏线程仅提交快照。串行处理读档、写盘与结算，避免存档回退或重复发送。
    private Task Enqueue(Func<Task> work)
    {
        Task previous = _tail;
        return _tail = Task.Run(async () =>
        {
            try
            {
                await previous.ConfigureAwait(false);
                await work().ConfigureAwait(false);
            }
            catch (Exception)
            {
                // 遥测失败直接丢弃，不重试、不记录请求内容。
            }
        });
    }

    internal Task Start(ulong localKey, bool fresh, bool multiplayer, int ascension, int players, BanSnapshot? bans,
        int restoredFloor = 0)
    {
        if (_consent == null) return Task.CompletedTask;
        CancellationToken token = _consent.Token;
        return Enqueue(() =>
        {
            _run = null;
            if (token.IsCancellationRequested) return Task.CompletedTask;
            _slot = Path.Combine(directory, multiplayer ? "multi.json" : "solo.json");
            if (fresh)
            {
                _run = new(localKey, ascension, players, bans);
                Save();
            }
            else if (File.Exists(_slot))
            {
                var saved = JsonSerializer.Deserialize<TelemetryRunData>(File.ReadAllText(_slot));
                if (saved?.LocalKey == localKey && saved.Players == players && saved.Ascension == ascension &&
                    (saved.Bans == null) == (bans == null))
                {
                    saved.Visits.RemoveAll(v => v.Floor > restoredFloor);
                    _run = saved;
                }
            }
            return Task.CompletedTask;
        });
    }

    internal Task Update(Action<TelemetryRunData> change)
    {
        if (_consent == null) return Task.CompletedTask;
        var token = _consent.Token;
        return Enqueue(() =>
        {
            if (_run != null && !token.IsCancellationRequested)
            {
                change(_run);
                Save();
            }
            return Task.CompletedTask;
        });
    }

    private void Save()
    {
        Directory.CreateDirectory(directory);
        File.WriteAllText(_slot + ".tmp", JsonSerializer.Serialize(_run));
        File.Move(_slot + ".tmp", _slot, overwrite: true);
    }

    internal Task Finish(ulong localKey, long seconds, bool cleared, bool abandoned, string? lostEncounter)
    {
        if (_consent == null) return Task.CompletedTask;
        var token = _consent.Token;
        return Enqueue(async () =>
        {
            var run = _run;
            if (run == null || run.LocalKey != localKey || token.IsCancellationRequested) return;
            _run = null;
            File.Delete(_slot);
            await Upload(run, seconds, cleared, abandoned, lostEncounter, token).ConfigureAwait(false);
        });
    }

    /// <summary>主菜单放弃/删除存档时结算：进程已重启，只能从槽位文件取回本机记录。</summary>
    internal Task FinishSaved(ulong localKey, bool multiplayer, long seconds, bool cleared, bool abandoned,
        string? lostEncounter, IReadOnlyDictionary<(int Act, int Floor, string Encounter), int>? damage = null)
    {
        if (_consent == null) return Task.CompletedTask;
        var token = _consent.Token;
        return Enqueue(async () =>
        {
            string slot = Path.Combine(directory, multiplayer ? "multi.json" : "solo.json");
            if (!File.Exists(slot) || token.IsCancellationRequested) return;
            var saved = JsonSerializer.Deserialize<TelemetryRunData>(File.ReadAllText(slot));
            if (saved == null || saved.LocalKey != localKey) return;
            // 先删槽位：结算中途退出也不能让同一局重复上传。
            File.Delete(slot);
            if (_run?.LocalKey == localKey) _run = null;
            if (damage != null) saved.ApplyChallengeDamage(damage);
            await Upload(saved, seconds, cleared, abandoned, lostEncounter, token).ConfigureAwait(false);
        });
    }

    private async Task Upload(TelemetryRunData run, long seconds, bool cleared, bool abandoned, string? lostEncounter,
        CancellationToken token)
    {
        var events = run.Finish(seconds, cleared, abandoned, lostEncounter);
        if (events.Count == 0) return;
        string id = GetLocalId();
        foreach (var group in events.Chunk(20))
        {
            token.ThrowIfCancellationRequested();
            var batch = group.Select(e =>
            {
                e.Properties["mod_id"] = ModId;
                e.Properties["mod_version"] = modVersion;
                e.Properties["game_version"] = gameVersion;
                return new { @event = e.Name, distinct_id = id, properties = e.Properties };
            }).ToArray();
            using var response = await _http.Value.PostAsJsonAsync(Endpoint,
                new { api_key = "proxy", batch }, token).ConfigureAwait(false);
        }
    }

    private string GetLocalId()
    {
        string path = Path.Combine(directory, "telemetry-id");
        if (File.Exists(path) && Guid.TryParseExact(File.ReadAllText(path), "D", out var id) && id != Guid.Empty)
            return id.ToString("D");
        string created = Guid.NewGuid().ToString("D");
        File.WriteAllText(path, created);
        return created;
    }
}
