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

Describe important changes/retained choices, operations affected, and time/memory trade-offs.

i have added a locations dictionary to the world data. This means i can use a dictionary lookup instead of a linear search when searching for locations by id, however to make the dictionary i had to linearlly loop through the locations in the world data constructor. It is still faster as the world data constructor only runs once while searching for locations by id happens a lot. The elapsed time from running the baseline has gone down to around 390m.

I have also added a dictionary for finding connections the dictionary id is the id for the fromId and it contains a list of every connection from that id. This means finding outgoing connections is as simple as taking the count of the list. This does also mean it takes longer to generate the world as it has to add the connections to the dictionary. But it is a worthwhile tradeoff as we only generate the world once and run the queries many times. The current baseline time is now around 2ms including generating the world

## 3. Algorithms and adaptation

Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.

The route finder has a priority queue as the frontier.
It checks every neighbor of the current node and checks if the total cost to get there is lower than the current lowest cost to that node, if it is it updates the bestcost and adds that node to the priority queue with the cost as the priority.
The route finder also keeps track of where it came from in a dictionary if it finds a better way to reach a location it updates the dictionary.
Once the frontier deques the target it has found the best path and reconstructs it using the cameFrom dictionary.

The travel budget query works similarly in the way it looks through the graph the difference is that it stops when the frontier is empty and then it checks all the best costs, if one of them is lower or equal to the max cost it gets added to the result.

## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | Dictionary Lookup | O(1) | There is now a dictionary with every id an location associated with it which makes finding locations faster |
| Get outgoing connections | Dictionary Lookup | O(1) | I added a dictionary that contains the Id of a location and a list of every connection that goes from that location so when you look for every connection from an id you can just look at the dictionary entry |
| Priority queue enqueue | Recursive sifting up | O(log n) | It adds an entry to the bottom of the heap and then switches its position with its parent if the parent has higher priority then repeats untill the parent is lower or equal to the enqueued entry |
| Priority queue dequeue-min |Return heap[0] then recursivly sift down | O(log n)| Removes the first entry and then puts the last entry at the top and then pushes it down until the invariant is restored |
| Route finding | Dijikstras algorithm | O((E+V) log V) | |

## 5. Correctness and testing

Important tests/edge cases and what they demonstrate.

PriorityQueue_DequesInOrder - Ensures that the queue functions as a priority queue and makes sure that when you dequeue multiple times it goes in the priority order.

Dijkstra_StopsIfCantReachGoal - Tests that the route finder returns false and an empty path if there is no path.

One test makes sure that the invariant remains when you enqueue and it works properly with multiple enqueues and dequeues.

Reachability_FindsWhenMultipleWaysToReach tests if it finds a way to a place with 14 cost when there is another route to that place that costs 15



## 6. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.

Original Baseline


 ```
 Locations: 2500
 Connections: 9800 
 Iterations: 5000
 Elapsed 434 ms
 Checksum: 6267100
```
Rerunning the baseline after changing finding locations and connections implementation



 ```
 Locations: 2500
 Connections: 9800 
 Iterations: 5000
 Elapsed 0 ms
 Checksum: 6267100
```
It became much faster because instead of having to do linear searches to find location by id and find outgoing connections it instead used a dictionary lookup which is basically instant.

World preparation (I replaced the baseline code with just repreparing the world)
Original 1927ms
End 3382ms

this is slower but it doesnt matter because most of the time the world is only prepared once and this allows the repeated query workload to be much faster


## 7. Development reflection

Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.
I was surprised when I ran the baseline after making a few changes and it took 0ms but i realized it was because most of the work was moved to constructing the world and that was not a part of the stopwatch.

The route reconstruction was broken for a bit before i realized i needed to reverse the output so the list would be in the correct order.

## 8. Tools and AI assistance

Briefly describe relevant assistance, if any.
I have not used any AI tools

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
Not applicable
