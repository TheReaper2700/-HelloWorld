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

    [Test]
    public void TestStopLeft() {
        testPlayer.SetMoveLeft(true);
        testPlayer.SetMoveLeft(false);
        Assert.AreEqual(0.0f, ((DynamicShape)testPlayer.Shape).Velocity.X);
        
    }

      [Test]
    public void TestKeyHandlerLeftPress() {
        
        testPlayer.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Left);
        Assert.AreEqual(-0.01f, ((DynamicShape)testPlayer.Shape).Velocity.X);
    }

      [Test]
    public void TestKeyHandlerRightPress() {
        
        testPlayer.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Right);
        Assert.AreEqual(0.01f, ((DynamicShape)testPlayer.Shape).Velocity.X);
    }

      // Test 15: KeyHandler - andre taster påvirker ikke
    [Test]
    public void TestKeyHandlerOtherKeys() {
        testPlayer.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Up);
        
        Assert.AreEqual(0.0f, ((DynamicShape)testPlayer.Shape).Velocity.X);
    }

     // Test 16: Player starter med velocity 0
    [Test]
    public void TestInitialVelocity() {
        Assert.AreEqual(0.0f, ((DynamicShape)testPlayer.Shape).Velocity.X);
        Assert.AreEqual(0.0f, ((DynamicShape)testPlayer.Shape).Velocity.Y);
    }

    
     // Test 17: Move kaldes uden at ændre velocity
    [Test]
    public void TestMoveWithoutVelocity() {
        // Arrange
        float startX = testPlayer.Shape.Position.X;
        
        testPlayer.Move();
        
        // position skal være uændret (velocity = 0)
        Assert.AreEqual(startX, testPlayer.Shape.Position.X);
    }



}