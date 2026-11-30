// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decision D5). AI-generated.
//
// SM-VER-004: CI must fail the build on any failing test. This test fails on purpose, on a branch that
// is never merged, so that CI's answer to a failing test can be seen and recorded (README §12.1).

namespace SecretModel.Tests.Verification;

[TestClass]
public sealed class CiFailsOnPurpose
{
    [TestMethod]
    [TestCategory("SM-VER-004")]
    public void ThisTestFailsOnPurpose() => Assert.Fail("Fails on purpose (SM-VER-004): this branch is never merged.");
}
