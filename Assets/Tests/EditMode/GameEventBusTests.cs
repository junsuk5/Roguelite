using System;
using NUnit.Framework;
using Roguelite.Prototype.Common;
using Roguelite.Prototype.Domain;

namespace Roguelite.Prototype.Tests.EditMode
{
    public sealed class GameEventBusTests
    {
        [SetUp]
        public void SetUp()
        {
            GameEventBus.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            GameEventBus.ClearAll();
        }

        [Test]
        public void Publish_DeliversPayloadToMatchingSubscriberOnly()
        {
            int receivedExp = 0;
            int enemyKills = 0;

            GameEventBus.Subscribe<ExpCollectedEvent>(evt => receivedExp += evt.Amount);
            GameEventBus.Subscribe<EnemyKilledEvent>(_ => enemyKills++);

            GameEventBus.Publish(new ExpCollectedEvent(25));

            Assert.AreEqual(25, receivedExp);
            Assert.AreEqual(0, enemyKills);
        }

        [Test]
        public void Subscribe_SameHandlerTwice_InvokesOnlyOnce()
        {
            int callCount = 0;
            Action<EnemyKilledEvent> handler = _ => callCount++;

            GameEventBus.Subscribe(handler);
            GameEventBus.Subscribe(handler);

            GameEventBus.Publish(new EnemyKilledEvent());

            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void Unsubscribe_StopsReceivingFutureEvents()
        {
            int callCount = 0;
            Action<EnemyKilledEvent> handler = _ => callCount++;

            GameEventBus.Subscribe(handler);
            GameEventBus.Publish(new EnemyKilledEvent());
            GameEventBus.Unsubscribe(handler);
            GameEventBus.Publish(new EnemyKilledEvent());

            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void NullHandlersAndEmptyPublish_DoNotThrow()
        {
            Assert.DoesNotThrow(() =>
            {
                GameEventBus.Subscribe<EnemyKilledEvent>(null);
                GameEventBus.Unsubscribe<EnemyKilledEvent>(null);
                GameEventBus.Publish(new EnemyKilledEvent());
                GameEventBus.Publish(new CameraShakeRequestedEvent(0.5f));
            });
        }

        [Test]
        public void ClearAll_RemovesAllSubscribersAcrossEventTypes()
        {
            int hits = 0;
            GameEventBus.Subscribe<EnemyKilledEvent>(_ => hits++);
            GameEventBus.Subscribe<ExpCollectedEvent>(_ => hits++);

            GameEventBus.ClearAll();
            GameEventBus.Publish(new EnemyKilledEvent());
            GameEventBus.Publish(new ExpCollectedEvent(10));

            Assert.AreEqual(0, hits);
        }

        [Test]
        public void Publish_HandlerUnsubscribesSelfDuringDispatch_StillInvokesRemainingSubscribers()
        {
            int firstCalls = 0;
            int secondCalls = 0;

            Action<EnemyKilledEvent> secondHandler = null;
            secondHandler = _ =>
            {
                secondCalls++;
                GameEventBus.Unsubscribe(secondHandler);
            };

            GameEventBus.Subscribe<EnemyKilledEvent>(_ => firstCalls++);
            GameEventBus.Subscribe(secondHandler);

            GameEventBus.Publish(new EnemyKilledEvent());
            GameEventBus.Publish(new EnemyKilledEvent());

            Assert.AreEqual(2, firstCalls);
            Assert.AreEqual(1, secondCalls);
        }

        [Test]
        public void Publish_HandlerClearsAllDuringDispatch_DoesNotThrow()
        {
            int calls = 0;
            GameEventBus.Subscribe<EnemyKilledEvent>(_ =>
            {
                calls++;
                GameEventBus.ClearAll();
            });
            GameEventBus.Subscribe<EnemyKilledEvent>(_ => calls++);

            Assert.DoesNotThrow(() => GameEventBus.Publish(new EnemyKilledEvent()));
            Assert.AreEqual(2, calls);

            GameEventBus.Publish(new EnemyKilledEvent());
            Assert.AreEqual(2, calls);
        }
    }
}
