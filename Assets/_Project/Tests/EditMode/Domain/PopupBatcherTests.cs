using _Project.Scoring;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class PopupBatcherTests
    {
        private const float Frame = 1f / 60f;

        [Test]
        public void TryTake_StreamOfPoints_SumOfPopupsEqualsScore()
        {
            var batcher = new PopupBatcher();
            int shown = 0;
            int added = 0;

            for (int i = 0; i < 600; i++)
            {
                int points = i % 7;
                batcher.Add(points);
                added += points;

                if (batcher.TryTake(Frame, 0, out int popup))
                {
                    shown += popup;
                }
            }

            batcher.TryTake(1f, 0, out int rest);
            Assert.That(shown + rest, Is.EqualTo(added));
        }

        [Test]
        public void TryTake_StreamOfPoints_IsNotFasterThanInterval()
        {
            var batcher = new PopupBatcher();
            int popups = 0;

            for (int i = 0; i < 60; i++)
            {
                batcher.Add(5);
                popups += batcher.TryTake(Frame, 0, out _) ? 1 : 0;
            }

            Assert.That(popups, Is.InRange(8, 11));
        }

        [Test]
        public void TryTake_ScreenIsFull_KeepsPointsForLater()
        {
            var batcher = new PopupBatcher();
            batcher.Add(3);
            Assert.That(batcher.TryTake(1f, PopupBatcher.MaxVisible, out _), Is.False);
            batcher.Add(4);
            Assert.That(batcher.TryTake(1f, PopupBatcher.MaxVisible - 1, out int points), Is.True);
            Assert.That(points, Is.EqualTo(7));
        }

        [Test]
        public void TryTake_NothingAdded_ReturnsFalse()
        {
            Assert.That(new PopupBatcher().TryTake(1f, 0, out int points), Is.False);
            Assert.That(points, Is.Zero);
        }
    }
}
