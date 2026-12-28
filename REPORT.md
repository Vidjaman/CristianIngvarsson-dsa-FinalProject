# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1. Initial analysis

- How are locations and connections represented in the baseline?
Locations are classes that have an Id, Name, Position and a Type
Positions are variables with an x and y.
Connection are classes that have the Id you start from, the id it goes to and the cost.

- Which operations appear frequent?
Searching for locations by Id and finding outgoing connections.
- Which operation(s) do you predict may scale poorly?
Finding connections is done by linearly searching through every connection which could get expensive with bigger worlds with many connections
Finding by id also uses linear search which could also scale poorly, it will probably be faster than finding connections as there will be more connections than locations
- What will you investigate first?
Probably the finding by Id as it should be easiest to simplify

## 2. Data representation
.

i have added a locations dictionary to the world data. This means i can use a dictionary lookup instead of a linear search when searching for locations by id, however to make the dictionary i had to linearly loop through the locations in the world data constructor which makes world preparation slower and it also uses more memory. 

I have also added a dictionary containing outgoing connections from a location which makes finding those faster, simlarly this makes the preparation slower and makes the program use more memory at the cost of speed, but the old way of finding connections was even slower than finding locations by id so this is a big improvement.

## 3. Algorithms and adaptation

The route finder looks at every connection from the starting location and adds it to a priority queue with the cost of the connection as the priority. When it dequeues a connection it will add the total cost to reach the connection's location to a dictionary called bestCost, if the location is already contained in the dictionary it will set bestCost only if the new routes cost is lower than the alredy found cost. The algorithm continously dequeues connections from the frontier, sets the best cost and adds every new connection to the queue. Once it finds the target location it wont stop immediately since there could be a better route. It stops as soon as the target is dequeued since the lowest cost route will always be dequeued first. The route finder also keeps track of where it came from in a dictionary if it finds a better way to reach a location it updates the dictionary.
Once the frontier deques the target it has found the best path and reconstructs it using the cameFrom dictionary.

The travel budget query works similarly in the way it looks through the graph the difference is that it stops when the dequed entry has a higher bestCost than the max allowed cost, it will then check every entry in bestCost, if one of them is lower or equal to the budget the location gets added to the result.


## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | Dictionary Lookup | O(1) | Dictionary lookups don't have to search through the list. They get the object directly |
| Get outgoing connections | Dictionary Lookup | O(1) | Same reasoning as finding by id, If it has to look at every connection from a node the complexity will be O(c)  |
| Priority queue enqueue | Recursive sifting up | O(log n) | Because the heap doesnt have to be in perfect sorted order it becomes much faster to place the new entry in the correct place |
| Priority queue dequeue-min |get heap[0] then recursivly sift down then return heap[0] | O(log n)| Similar to enqueing finding the lowest priority is O(1) and restoring the invariant takes O(log n) |
| Route finding | Dijikstras algorithm | O((E+V) log E) | The complexity comes down to adding E entrys to a min heap priority queue and popping E entrys from a priority queue, both are O(log E), as well as initialising the nodes which is O(V) 

## 5. Correctness and testing

Important tests/edge cases and what they demonstrate.

PriorityQueue_DequesInOrder - Ensures that the queue functions as a priority queue and makes sure that when you dequeue multiple times it goes in the priority order.

Dijkstra_StopsIfCantReachGoal - Tests that the route finder returns false and an empty path if there is no path to the goal.

PriorityQueue_MultiplueEnqueuesAndDequeues - makes sure that the invariant remains when you enqueue and it works properly with multiple enqueues and dequeues.

Reachability_FindsWhenMultipleWaysToReach - tests that the reachability query reports a location as reachable when there are multiple ways of reaching it and only one is within the budget.

Dijkstra_ReconstructsRoute - ensures that the route reconstruction is working

FindOutgoingConnections_ReturnsEmptyListIfNoConnections - ensures that if a location has no connection it doesnt return null



## 6. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.

| Operation         | Before | After     | Explanation                                                                                                                                                       |
|-------------------|--------|-----------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Baseline          | 585ms | 0ms | Dictionary lookups are basically instant making the time become 0                                                                                                 |
| World Preparation | 4ms | 6ms | Sorting the nodes and connections into dictionaries makes it take slightly longer but it is well made up for it by allowing the world queries to use dictionaries |
| Allocated Bytes Difference  | 1537336 | 1747144 | Dictionary lookups, while faster, do use more memory which is a trade off |


Why is an asymptotically better approach not guaranteed to be faster for every tiny input?
Because it cares more about how it scales for larger inputs and not about optimising for every input.

If the world became much larger it would be good to investigate the memory usage from the world preparation as it would have to a lot more dictionary queries

## 7. Development reflection



When i was analyzing the allocated memory differences the after result came out as 0 which i thought was wierd because the memory usage should have gone up. I realized eventually that while the difference was 0 the total memory usage had gone up from the original baseline and i realized i should had set the original bytes used before the world queries instead of at the very start of the baseline.

## 8. Tools and AI assistance

Briefly describe relevant assistance, if any.
I have not used any AI tools

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
Not applicable
