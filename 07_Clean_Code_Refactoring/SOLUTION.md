# Lab 07 – Review checklist

- Names communicate intent (`CalculateGrandTotal`, not `Calc1`).
- Validate inputs at boundaries.
- Keep business logic separate from HTTP/controller concerns.
- Use constants/options for business values instead of unexplained literals.
- Return or handle errors intentionally; do not use empty catch blocks.
- Inject dependencies through interfaces where substitution/testing is useful.
- Add structured logs for operational events, but never log passwords, tokens, secrets or unnecessary personal data.
