# Execution Policy

## Default Policy
- max_step_retries: 1
- max_pipeline_restarts: 1
- max_total_steps: 100
- max_total_duration_seconds: 300
- on_gate_zero_result: fallback_to_last_agent_output

## Override Priority
1. Run-level override
2. Pipeline version policy
3. System default policy

## Behavior Matrix
- Continue: proceed to next step
- RetryPrevious: retry previous step if retry budget remains
- RestartPipeline: restart if restart budget remains
- Stop: stop successfully
- Fail: stop with error

## Guardrails
- Hard stop on budget exhaustion
- Hard stop on cycle/loop detection
- Emit clear failure reason in run metadata