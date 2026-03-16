using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using Galaga.GameEvents;
using Galaga.Movement;

namespace Galaga;

public class Enemy : Entity {

    private GameEventBus gameEventBus;
    private IMovementStrategy movementStrategy; // ← Felt til movement-strategi

    public Enemy(DynamicShape shape, IBaseImage image, GameEventBus gameEventBus, IMovementStrategy movementStrategy)
        : base(shape, image) {
        this.gameEventBus = gameEventBus;
        this.movementStrategy = movementStrategy; 
    }

    public void Move() {
        movementStrategy.Move(this); 
    }

    public void DestroyEnemy() {
        gameEventBus.RegisterEvent(
            new AddExplosionEvent(Shape.Position, Shape.Extent)
        );
        DeleteEntity();
    }
}