using System;
using NUnit.Framework;
using FrontierDispatch.Core;

namespace FrontierDispatch.Tests
{
    /// <summary>
    /// Small contract examples for later assignment phases.
    ///
    /// These are not an exhaustive assignment test suite.
    /// Students are expected to enable the relevant tests as they reach each
    /// phase and add meaningful tests of their own, including edge cases.
    /// </summary>
    public sealed class AssignmentStarterTests
    {
        // These tests document later assignment contracts without making the
        // untouched baseline red. Remove Ignore when you reach the named phase.
        
        // Phase 3
        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
        }
        // Phase 3
        [Test]
        public void Dequeue_OnEmptyQueue_Throws()
        {
            var queue = new MinPriorityQueue<string>();

            Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
        }

        // Phase 4
        [Test]
        public void Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 0);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(0));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0 }));
        }
        
        // Phase 4
        [Test]
        public void Dijkstra_ReturnsCheapestRoute()
        {
            var routeFinder = new DijkstraRouteFinder(
                WorldDatasetFactory.CreateSmall());

            var result = routeFinder.FindRoute(0, 6);

            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(11));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0, 5, 6 }));
        }
        
        // Phase 4
        [Test]
        public void Peek_ReturnsLowestPriority_WithoutRemovingIt()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("big", 9);
            queue.Enqueue("small", 1);

            Assert.That(queue.Peek(), Is.EqualTo("small"));
            Assert.That(queue.Count, Is.EqualTo(2));
        }
        
        
        // Phase 5
        [Test]
        public void Reachability_ZeroBudget_IncludesStartAtZeroCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 0);
            Assert.That(result.ContainsKey(0), Is.True);
            Assert.That(result[0], Is.EqualTo(0));
        }
        // Phase 5
        [Test]
        public void Reachability_ReturnsExpectedLocations()
        {
            var query = new ReachabilityQuery(
                WorldDatasetFactory.CreateSmall());

            var result = query.FindReachable(0, 10);

            Assert.That(result.Count, Is.EqualTo(5));

            Assert.That(result[0], Is.EqualTo(0));
            Assert.That(result[1], Is.EqualTo(9));
            Assert.That(result[5], Is.EqualTo(5));
            Assert.That(result[10], Is.EqualTo(7));
            Assert.That(result[11], Is.EqualTo(10));

            Assert.That(result.ContainsKey(6), Is.False);
        }
        // Phase 5
        [Test]
        public void Reachability_MaxCost_ReturnsLowerThanMaxCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 10);
             
            int highestCost = 0;
            foreach (var value in result.Values)
            {
                if (value > highestCost)
                {
                    highestCost = value;
                }
            }
             
            Assert.That(highestCost, Is.LessThanOrEqualTo(10));
            
        }
        
        
        
    }
}
