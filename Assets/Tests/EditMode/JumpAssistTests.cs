using NUnit.Framework;
using NostaljiKapisi.Logic.Platformer;

namespace NostaljiKapisi.Tests
{
    public class JumpAssistTests
    {
        const float Dt = 0.02f;
        JumpAssist _jump;

        [SetUp]
        public void SetUp() { _jump = new JumpAssist(new JumpAssistSettings()); }

        [Test]
        public void JumpsWhenGroundedAndPressed()
        {
            _jump.Tick(Dt, true, 0f);
            _jump.PressJump();
            Assert.IsTrue(_jump.Tick(Dt, true, 0f));
        }

        [Test]
        public void CoyoteTimeAllowsLateJump()
        {
            _jump.Tick(Dt, true, 0f);
            for (int i = 0; i < 3; i++) _jump.Tick(Dt, false, -1f); // 0.06 s in the air
            _jump.PressJump();
            Assert.IsTrue(_jump.Tick(Dt, false, -1f));
        }

        [Test]
        public void TooLateAfterCoyoteWindow()
        {
            _jump.Tick(Dt, true, 0f);
            for (int i = 0; i < 8; i++) _jump.Tick(Dt, false, -1f); // 0.16 s
            _jump.PressJump();
            Assert.IsFalse(_jump.Tick(Dt, false, -1f));
        }

        [Test]
        public void BufferedPressJumpsOnLanding()
        {
            _jump.Tick(Dt, false, -3f);
            _jump.PressJump();
            Assert.IsFalse(_jump.Tick(Dt, false, -3f));
            Assert.IsFalse(_jump.Tick(Dt, false, -3f));
            Assert.IsTrue(_jump.Tick(Dt, true, 0f), "pressed 0.04 s before landing");
        }

        [Test]
        public void BufferExpires()
        {
            _jump.Tick(Dt, false, -3f);
            _jump.PressJump();
            for (int i = 0; i < 8; i++) _jump.Tick(Dt, false, -3f);
            Assert.IsFalse(_jump.Tick(Dt, true, 0f));
        }

        [Test]
        public void NoDoubleJumpFromCoyote()
        {
            _jump.Tick(Dt, true, 0f);
            _jump.PressJump();
            Assert.IsTrue(_jump.Tick(Dt, true, 0f));
            _jump.PressJump();
            Assert.IsFalse(_jump.Tick(Dt, false, 5f));
        }

        [Test]
        public void ReleasingWhileRisingCutsVelocity()
        {
            _jump.Tick(Dt, true, 0f);
            _jump.PressJump();
            _jump.Tick(Dt, true, 0f);
            Assert.AreEqual(5f, _jump.OnJumpReleased(10f), 0.0001);
            Assert.AreEqual(-2f, _jump.OnJumpReleased(-2f), 0.0001, "falling is untouched");
        }
    }
}
