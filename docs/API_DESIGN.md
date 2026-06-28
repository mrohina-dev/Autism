# API Design

Base path: `/api/v1`

Authentication:

- `POST /auth/login`
- `POST /auth/refresh`
- `POST /auth/logout`
- `POST /auth/invitations/accept`

Tenancy:

- `GET /tenants/current`
- `GET /tenants/{tenantId}/members`
- `POST /tenants/{tenantId}/members`

Patient profiles:

- `GET /patients`
- `POST /patients`
- `GET /patients/{patientId}`
- `PATCH /patients/{patientId}`
- `GET /patients/{patientId}/timeline`
- `POST /patients/{patientId}/files`

Assessments:

- `GET /assessment-templates`
- `POST /patients/{patientId}/assessments`
- `GET /patients/{patientId}/assessments/{assessmentId}`
- `POST /patients/{patientId}/assessments/{assessmentId}/submit`
- `GET /patients/{patientId}/assessments/{assessmentId}/score`

Care plans:

- `GET /patients/{patientId}/care-plans/current`
- `POST /patients/{patientId}/care-plans`
- `POST /care-plans/{carePlanId}/goals`
- `POST /care-plans/{carePlanId}/exercises`

Sessions and appointments:

- `GET /therapists/{therapistId}/availability`
- `POST /appointments`
- `PATCH /appointments/{appointmentId}`
- `POST /therapy-sessions`
- `GET /patients/{patientId}/therapy-sessions`

AI:

- `POST /ai/chat`
- `POST /ai/recommendations`
- `POST /ai/assessments/analyze`
- `POST /ai/documents/ingest`
- `GET /ai/search?query=...`

Analytics:

- `GET /analytics/clinic-kpis`
- `GET /analytics/patient-progress/{patientId}`
- `GET /analytics/behavior-trends/{patientId}`

## Example Request

```http
POST /api/v1/patients/{patientId}/assessments/{assessmentId}/submit
Authorization: Bearer <token>
X-Tenant-Id: tenant_123
Content-Type: application/json

{
  "answers": [
    { "questionId": "q_eye_contact", "value": 2 },
    { "questionId": "q_routine_distress", "value": 4 }
  ]
}
```

## Error Envelope

```json
{
  "traceId": "00-...",
  "code": "validation.failed",
  "message": "One or more validation errors occurred.",
  "details": [
    { "field": "answers", "message": "At least one answer is required." }
  ]
}
```

