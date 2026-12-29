using System;
using NUnit.Framework;
using FrontierDispatch.Core;
using System.Collections.Generic;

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

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));

            
        }
        [Test]
        public void PriorityQueue_DequeDequesInOrder()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
            Assert.That(queue.Dequeue(), Is.EqualTo("medium"));
            Assert.That(queue.Peek(), Is.EqualTo("expensive"));
            Assert.That(queue.Dequeue(), Is.EqualTo("expensive"));
        }
        [Test]
        public void PriorityQueue_MultiplueEnqueuesAndDequeues()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
       
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("medium"));
            queue.Enqueue("veryexpensive", 10);
            Assert.That(queue.Dequeue(), Is.EqualTo("expensive"));
        }

        [Test]
        public void Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 0);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(0));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0 }));
        }
        [Test]
        public void Dijkstra_StopsIfCantReachGoal()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(101, 903);
            Assert.That(result.Found, Is.False);
            Assert.That(result.TotalCost, Is.EqualTo(0));
           
        }
        [Test]
        public void Dijkstra_ReconstructsRoute()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(101, 901);
            Assert.That(result.LocationIds, Is.EqualTo(new List<int>() { 101,205,901} ));
           

        }
        [Test]
        public void Dijkstra_Finds()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 3);
            Assert.That(result.Found, Is.True);
           
        }

        [Test]
        public void Reachability_ZeroBudget_IncludesStartAtZeroCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 0);
            Assert.That(result.ContainsKey(0), Is.True);
            Assert.That(result[0], Is.EqualTo(0));
        }
        [Test]
        public void Reachability_IncludesReachable()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(101, 5);
            Assert.That(result.ContainsKey(101), Is.True);
            Assert.That(result.ContainsKey(310), Is.False);
            Assert.That(result.Count, Is.EqualTo(2));
        }
        [Test]
        public void Reachability_FindsWhenMultipleWaysToReach()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(101, 14);
            Assert.That(result.ContainsKey(734), Is.True);
   
        }
        [Test]
        public void Reachability_StopsWhenNoConnections()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(903, 14);
            Assert.That(result.Count, Is.EqualTo(1));

        }
    }
}
