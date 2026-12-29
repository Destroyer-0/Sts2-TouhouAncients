using System.Text.Json;
using TouhouAncients.Scripts.Telemetry;

static void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException(name);
    Console.WriteLine("PASS " + name);
}

string folder = Path.Combine(AppContext.BaseDirectory, Guid.NewGuid().ToString("N"));
var http = new FakeServer();
TouhouTelemetry NewClient() => new(folder, "Beta 0.20.7", "0.115.0", http);
var client = NewClient();
var bans = new BanSnapshot(["A", "B"], ["B"]);
var visit = new Visit(2, 18, "A", ["X", "Y"], "BOSS", false, "challenge");
await client.Start(10, true, false, 0, 1, bans);
await client.Update(r => r.Record(visit));
await client.Finish(10, 300, true, false, null);
Check(!Directory.Exists(folder) && http.Bodies.Count == 0, "no consent means no disk or HTTP");
client.SetConsent(true);
await client.Start(11, true, false, 0, 1, bans);
await client.Update(r => r.Record(visit));
await client.Finish(11, 299, true, false, null);
Check(http.Bodies.Count == 0 && !File.Exists(Path.Combine(folder, "telemetry-id")), "299 seconds excludes all events");

await client.Start(12, true, true, 7, 2, bans);
await client.Update(r => r.Record(visit));
await client.Update(r => r.Record(visit));
await client.Update(r => r.Victory(2, 18, "BOSS"));
Check(http.Bodies.Count == 0, "no mid-run uploads");
client = NewClient();
client.SetConsent(true);
await client.Start(12, false, true, 7, 2, new BanSnapshot(["A"], []), 18);
await client.Update(r => r.Victory(2, 18, "BOSS", ["X", "Y"], ["Y"]));
await client.Update(r => r.ApplyChallengeDamage(new Dictionary<(int, int, string), int>
    { [(2, 18, "BOSS")] = 0, [(2, 19, "BOSS")] = 99 }));
await client.Finish(12, 300, true, false, null);
await client.Finish(12, 300, true, false, null);
Check(http.Bodies.Count == 1, "exactly 300 seconds, restored once and not duplicated");
var host = http.Bodies.Single();
var rows = host.GetProperty("batch").EnumerateArray().ToArray();
var props = rows.ToDictionary(e => e.GetProperty("event").GetString()!, e => e.GetProperty("properties"));
string id = rows[0].GetProperty("distinct_id").GetString()!;
Check(Guid.TryParse(id, out _) && host.GetProperty("api_key").GetString() == "proxy" &&
    props.Count == 5 && props.Values.All(p => p.GetProperty("mod_id").GetString() == "TouhouAncients" &&
    p.GetProperty("cleared_act3").GetBoolean() && p.GetProperty("ascension").GetInt32() == 7 &&
    p.GetProperty("player_count").GetInt32() == 2) &&
    props.Values.Select(p => p.GetProperty("run_id").GetString()).Distinct().Count() == 1, "host event contract");
Check(props["ancient_config"].GetProperty("disabled_ancients")[0].GetString() == "B", "original config preserved");
Check(props["challenge_result"].GetProperty("damage_taken").GetInt32() == 0 &&
    props.Values.Count(p => p.TryGetProperty("damage_taken", out _)) == 1, "zero damage preserved only on challenge result");
Check(props["challenge_rewards"].GetProperty("offered_relics").GetArrayLength() == 2 &&
    props["challenge_rewards"].GetProperty("claimed_relics")[0].GetString() == "Y", "reward skip denominator");
Check(!host.ToString().Contains(folder) && !host.ToString().Contains("LocalKey", StringComparison.OrdinalIgnoreCase),
    "local slot and path excluded");

await client.Start(13, true, true, 0, 2, null);
await client.Update(r => r.Record(visit with { Act = 1, Floor = 1, Ancient = "DOREMY", CanLeave = true, Choice = "leave", Challenge = null }));
await client.Update(r => r.Record(visit with { Choice = "relic", Relic = "X" }));
await client.Update(r => r.Record(visit with { Act = 3, Floor = 35, Ancient = "C" }));
await client.Update(r => r.ApplyChallengeDamage(new Dictionary<(int, int, string), int>
    { [(2, 18, "BOSS")] = 91, [(3, 35, "BOSS")] = 23, [(3, 35, "OTHER")] = 99 }));
await client.Finish(13, 600, false, true, "BOSS");
var guest = http.Bodies[1].GetProperty("batch").EnumerateArray().ToArray();
Check(guest.All(e => e.GetProperty("event").GetString() != "ancient_config" &&
    e.GetProperty("distinct_id").GetString() == id) && guest.Length == 5, "guest personal data only, stable ID");
Check(guest[0].GetProperty("properties").GetProperty("can_leave").GetBoolean() &&
    guest[0].GetProperty("properties").GetProperty("result").GetString() == "leave" &&
    guest[1].GetProperty("properties").GetProperty("relic_id").GetString() == "X" &&
    guest[1].GetProperty("properties").GetProperty("can_challenge").GetBoolean(), "leave and relic decisions");
Check(guest[3].GetProperty("properties").GetProperty("result").GetString() == "loss" &&
    guest[4].GetProperty("properties").GetProperty("result").GetString() == "abandoned", "challenge loss and abandoned run");
Check(guest[3].GetProperty("properties").GetProperty("damage_taken").GetInt32() == 23,
    "guest loss uses matching act, floor and encounter");
var run = new TelemetryRunData(1, 0, 1, bans);
run.Record(visit);
run.Victory(2, 18, "BOSS");
Check(!run.Finish(400, false, true, null).Single(e => e.Name == "challenge_result").Properties.ContainsKey("damage_taken"),
    "missing history excluded instead of zero");
run.ApplyChallengeDamage(new Dictionary<(int, int, string), int> { [(2, 18, "BOSS")] = 42 });
Check((int)run.Finish(400, true, false, null).Single(e => e.Name == "challenge_result").Properties["damage_taken"] == 42,
    "victory records RunHistory damage");
Check(run.Finish(299, true, false, null).Count == 0, "short runs exclude damage");
Check(!run.Finish(400, false, true, null).Any(e => e.Name == "challenge_rewards"), "unfinished rewards never count as skips");
run.Victory(2, 18, "BOSS", ["X", "Y"], ["X"]);
run.Victory(2, 18, "BOSS", ["X", "Y"]);
Check(!run.Finish(400, false, true, null).Any(e => e.Name == "challenge_rewards"), "reopening rewards clears stale claims");
run.Victory(2, 18, "BOSS", ["X", "Y"], []);
Check(run.Finish(400, true, false, null).Count(e => e.Name == "challenge_rewards") == 1, "all rewards skipped after reload");

await client.Start(14, true, false, 0, 1, bans);
client.SetConsent(false);
client.SetConsent(true);
await client.Start(14, false, false, 0, 1, bans);
await client.Finish(14, 310, true, false, null);
Check(http.Bodies.Count == 2, "revoked run cannot be resumed");
http.Fail = true;
await client.Start(15, true, false, 0, 1, bans);
await client.Finish(15, 400, true, false, null);
Check(http.Failures == 1, "transport error swallowed without retry");
http.Fail = false;
http.Block = true;
await client.Start(16, true, false, 0, 1, bans);
var pending = client.Finish(16, 500, false, false, null);
await http.Started.Task.WaitAsync(TimeSpan.FromSeconds(3));
client.SetConsent(false);
await pending.WaitAsync(TimeSpan.FromSeconds(2));
Check(http.Cancelled, "opt-out cancels in-flight requests");
File.Delete(Path.Combine(folder, "telemetry-id"));
Directory.Delete(folder);

sealed class FakeServer : HttpMessageHandler
{
    internal readonly List<JsonElement> Bodies = [];
    internal bool Fail, Block, Cancelled;
    internal int Failures;
    internal readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        if (request.RequestUri!.AbsoluteUri != "https://sts2-telemetry-proxy.touhousts2mod.workers.dev/batch/" ||
            request.Method != HttpMethod.Post) throw new InvalidOperationException();
        if (Fail) { Failures++; throw new HttpRequestException(); }
        if (Block)
        {
            Started.TrySetResult();
            try { await Task.Delay(Timeout.Infinite, token); }
            catch (OperationCanceledException) { Cancelled = true; throw; }
        }
        Bodies.Add(JsonSerializer.Deserialize<JsonElement>(await request.Content!.ReadAsStringAsync(token)));
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK);
    }
}
