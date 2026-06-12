# DB Design v1 (In-Memory First, DB-Ready)

## Current Mode
- In-memory runtime only
- Schema defined now to avoid refactor later

## Core Entities
- prompt_template
- prompt_template_version
- agent_definition
- agent_config_version
- pipeline_definition
- pipeline_version
- pipeline_step
- step_transition
- project
- project_pipeline_link
- run
- run_step
- run_candidate
- run_gate_decision
- run_metric
- run_artifact
- experiment
- experiment_variant
- experiment_run_link

## Versioning Principle
- Definitions are mutable
- Versions are immutable
- Run always references versions, never mutable head

## Minimal Indexes
- run(idempotency_key)
- run(config_hash)
- pipeline_version(definition_id, version)
- prompt_template_version(template_id, version)