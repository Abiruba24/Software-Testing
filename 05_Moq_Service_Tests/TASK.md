# Lab 05 – Moq setup, returns and verification

Run the tests. Add a test for missing order (`ReturnsAsync((Order?)null)`) and assert `KeyNotFoundException`.
Add a test for invalid total and verify that repository SaveAsync is never called. Practise `It.Is`, `Times.Once`, `Times.Never`, callbacks and strict mocks.
