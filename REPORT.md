# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1. Initial analysis


I know this is incomplete but I'm sending it in still to get feedback and to know what I have to work on. 

- How are locations and connections represented in the baseline?

Locations by ints and "ids".
Connections by ints and fromLocationId.

- Which operations appear frequent?

Operations that appear the most is Linear search in FindLocationByID and FindOutgoingConnections.

- Which operation(s) do you predict may scale poorly? 

I think it will scale poorly because its a linear search, which tend to scale poorly when the data is bigger since it scales with O(n).

- What will you investigate first?
How to improve the speed of the Linear search to make it more efficient to use.




**----- BaseLine -----**

Test summary: total: 6; failed: 0; succeeded: 3; skipped: 3; duration: 2,0s
Build succeeded in 2,8s
PS C:\Users\casper.bengtsson2\Documents\GitHub\Data Structures and Algorithms, Individual Assignment> dotnet run --project Standalone/src/FrontierDispatch.App -- --baseline

Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 443 ms
Checksum: 6267100

Absolute time varies by machine. Keep this result for before/after comparison.


NOW
Allocated Memory: 3040 bytes
Baseline world-query workload
Locations: 6
Connections: 16
Iterations: 5000
Elapsed: 0 ms
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate



## 2. Data representation

Describe important changes/retained choices, operations affected, and time/memory trade-offs.

I removed code in WorldQuery so that it wouldn't loop when checking for connections and locations. Looping the process over and over takes too much memory and would make the tests slower. 

Since we need to find the locations by their ID I decided that adding dictionaries to store and keep track of the IDs was a good start. I added a dictionary that would store all the location IDs and another dictionary for the outgoing connections. That way the process of checking each of them is more optimized. Using dictionaries makes the tests way faster even though it might take more memory to run. Improving the speed of the tests was the main focus of this phaase and I think I succeeded in doing that. 

Here is what showed when I made a new baseline test after phase 2 to see how long it took for it to run through it.

**------- New Baseline -------**

Test summary: total: 6, failed: 0, succeeded: 3, skipped: 3, duration: 1,3s
Build succeeded in 2,2s
PS C:\Users\caspe\Documents\GitHub\Data-Structures-and-Algorithms-Individual-Assignment> dotnet run --project Standalone/src/FrontierDispatch.App -- --baseline

Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 0 ms
Checksum: 6267100

Absolute time varies by machine. Keep this result for before/after comparison.
## 3. Algorithms and adaptation

Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.

The goal of this part is to return all the locations, also called nodes further down, and to not go over the travel budget using Djikstras algorithm.
The Djikstra algorithm finds the shortest path between two nodes. The way it does that is it checks all the nearby paths and nodes between them from the starting node, and makes a path that is the fastest or cheapest way to the target node. It also checks if the closest node is one it already has traveled to or not, as to not spend extra time or budget on nodes it has already visited. 

An effiecient way of doing that while also not going over a travel budget is to store the lowest possible value/cost of reaching a node. Right now that is 0. Then checking the lowest possible cost against the cost of traveling to the closest node. After that is done that cost is added to the budget so we know how much we have left. That same number replaces the 0 we had in the beginning and is now the number we use to check against the next bunch of connections. If the next node is cheaper than the previous, that new lower number replaces the "base" number used for checking the travel cost. The code then does the same thing again until the target node is reached.
## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | LocationID in Dictionary| O(1)| Dictionary lookup, fast but takes up more memory.|
| Get outgoing connections | Dictionary with list| O(1) becuse of list| The lookup with dictionary returns a list of the ones nearby. Then it has to go through them also which takes longer.|
| Priority queue enqueue | Binary min-heap stored in list| O(log n)| The binary min-heap has log n levels.|
| Priority queue dequeue-min | Binary min-heap stored in list| O(log n)| Same as above that it has log n levels.|
| Route finding | Djikstra with binary min-heap| O(E log V)| Checks each connection to find the cheapest route.|

The cost for finding locations and getting the outgoing connections is the same for almost everything. It will take O(1) usually as they both use a dictionary. 


## 5. Correctness and testing

Important tests/edge cases and what they demonstrate.

I did a couple of tests along the way. These are the ones I did:

* PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst
* Dequeue_OnEmptyQueue_Throws
* Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute

I enabled those tests to check that the priority queue removes the lowest priority, that the starting position is included in the budget and that the starting location has a cost value of 0 that is correctly returned when checked. 
## 6. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.

| Measurement| Start | End|
| --- | --- | --- |
| World build time | | |
| Allocations per run      |                         |     |
| Queries         |                         |     |
| Allocated query run |                         |     |
| Checksum                  |                         |     |


## 7. Development reflection

Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.

I thought I would write most of the code in WorldQuery when I first read the assignment and the requiered files. But after discussing the assignment with a few classmates I decided to add my dictionaries and the rest to WorldData instead. I did try at first to write in Query but found that I got a few bugs and didn't really understand the code in the beginning of the script. But talking with others helped me in how to continue as I felt a bit stuck. 

## 8. Tools and AI assistance

Briefly describe relevant assistance, if any.

I have used AI assistance in the form of getting a clearer understanding of the assignment and certain parts of the assignment document. I thought some sentences were a bit too formally written to understand. AI has also helped in describing concepts that I found difficult to understand. It showed basic examples in pseudocode. 

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.

I did not try to reach a VG grade, because of not enough time.