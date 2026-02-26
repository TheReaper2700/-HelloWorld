namespace GalagaTests;

using NUnit.Framework;
using Galaga;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Input;

public class TestsPlayer {
    public Player testPlayer = null!;
    public Player testPlayer2 = null!;

    [SetUp]
    public void Setup() {
        testPlayer = new Player(
            new DynamicShape(new Vector2(0.45f, 0.1f), new Vector2(0.1f, 0.1f)),
            new Image("GalagaTests.Images.Player.png"));
        testPlayer2 = new Player(
            new DynamicShape(new Vector2(0.99f, 0.1f), new Vector2(0.1f, 0.1f)),
            new NoImage());
    }

  [Test]
    public void TestMoveRight() {
        testPlayer.SetMoveRight(true);
        Assert.AreEqual(0.01f, ((DynamicShape)testPlayer.Shape).Velocity.X);
    }
    [Test]
    public void TestMoveLeft() {
        testPlayer.SetMoveLeft(true);
        Assert.AreEqual(-0.01f, ((DynamicShape)testPlayer.Shape).Velocity.X);
    }

    [Test]
    public void TestStopRight() {
        testPlayer.SetMoveRight(true);
        testPlayer.SetMoveRight(false);
        Assert.AreEqual(0.0f, ((DynamicShape)testPlayer.Shape).Velocity.X);
        
    }

    // TODO: Your tests
}