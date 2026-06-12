import { FormEvent, useMemo, useState } from "react";

type RunResponse = {
  profile?: { id?: string; name?: string };
  metrics?: {
    candidateCount?: number;
    selectedCount?: number;
    passRate?: number;
    averageScore?: number;
  };
  selectedCandidates?: Array<{ id: string; content: string; score: number }>;
};

const ORCHESTRATOR_URL = "http://localhost:5101";
const MANAGEMENT_URL = "http://localhost:5102";

export default function App() {
  const [taskTitle, setTaskTitle] = useState("Generate a concise short text");
  const [taskDescription, setTaskDescription] = useState("Focus on clarity and consistent tone.");
  const [tone, setTone] = useState("balanced");
  const [temperature, setTemperature] = useState(0.7);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [result, setResult] = useState<RunResponse | null>(null);

  const payload = useMemo(
    () => ({
      profileId: "profile.default",
      taskTitle,
      taskDescription,
      dna: {
        tone
      },
      runtimeOptions: {
        temperature
      }
    }),
    [taskTitle, taskDescription, tone, temperature]
  );

  async function runPipeline(event: FormEvent) {
    event.preventDefault();
    setLoading(true);
    setError(null);

    try {
      const response = await fetch(`${ORCHESTRATOR_URL}/api/run`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify(payload)
      });

      if (!response.ok) {
        throw new Error(`Run failed: ${response.status}`);
      }

      const data = (await response.json()) as RunResponse;
      setResult(data);
    } catch (caughtError) {
      const message = caughtError instanceof Error ? caughtError.message : "Unknown error";
      setError(message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="page">
      <section className="card">
        <h1>SemanticChain Local UI</h1>
        <p>
          Backend services: <code>{ORCHESTRATOR_URL}</code> and <code>{MANAGEMENT_URL}</code>
        </p>

        <form onSubmit={runPipeline} className="form">
          <label>
            Task title
            <input value={taskTitle} onChange={(event) => setTaskTitle(event.target.value)} />
          </label>

          <label>
            Task description
            <textarea value={taskDescription} onChange={(event) => setTaskDescription(event.target.value)} />
          </label>

          <label>
            DNA tone
            <input value={tone} onChange={(event) => setTone(event.target.value)} />
          </label>

          <label>
            Temperature
            <input
              type="number"
              min={0}
              max={2}
              step={0.1}
              value={temperature}
              onChange={(event) => setTemperature(Number(event.target.value))}
            />
          </label>

          <button type="submit" disabled={loading}>
            {loading ? "Running..." : "Run pipeline"}
          </button>
        </form>

        {error && <p className="error">{error}</p>}

        {result && (
          <section className="result">
            <h2>Run result</h2>
            <pre>{JSON.stringify(result.metrics, null, 2)}</pre>
            <h3>Selected candidates</h3>
            <pre>{JSON.stringify(result.selectedCandidates, null, 2)}</pre>
          </section>
        )}
      </section>
    </main>
  );
}