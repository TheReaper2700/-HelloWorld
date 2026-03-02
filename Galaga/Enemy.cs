namespace Galaga;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using Galaga.GameEvents;

public class Enemy : Entity {

    private GameEventBus gameEventBus;

    public Enemy(DynamicShape shape, IBaseImage image, GameEventBus gameEventBus)
        : base(shape, image) {
        this.gameEventBus = gameEventBus;
    }

    public void DestroyEnemy() {
        gameEventBus.RegisterEvent(
            new AddExplosionEvent(Shape.Position, Shape.Extent)
        );
        DeleteEntity();
    }
}