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





## 2. Data representation

Describe important changes/retained choices, operations affected, and time/memory trade-offs.

I removed code in WorldQuery so that it wouldn't loop when checking for connections and locations. Looping the process over and over takes too much time and would affect the numbers in the end result.

Since we need to find the locations by their ID I decided that adding dictionaries to store and keep track of the IDs was a good start. I added a dictionary that would store all the location IDs and another dictionary for the outgoing connections. That way the process of checking each of them is more optimized. Using dictionaries makes the tests way faster even though it might take more memory to run. Improving the speed of the tests was the main focus of this phase and I think I succeeded in doing that. 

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
The Djikstra algorithm finds the shortest path between two nodes. The way it does that is it checks all the nodes between them from the starting node, and makes a path that is the fastest or cheapest way to the target node. It also checks if it has traveled to the nodes already or not, as to not spend extra time or budget on nodes it has already visited. So it doesn't check specific nodes it checks the node with the lowest travel cost using the priority queue.

An effiecient way of doing that while also not going over a travel budget is to store the lowest possible value/cost of reaching a node. 

The starting cost is 0. So we check that low cost against the cost of traveling to the next node. After that is done that cost is added to an accoumulative travel cost that we can keep adding the values into. The cost of that node replaces the 0 we had in the beginning and is now the number we use to check against the next bunch of connections. If the next node is cheaper than the previous, that new lower number replaces the "base" number used for checking the travel cost. The code then does the same thing again until all of the nodes that are reachable within the travel budget have been checked. 
## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | LocationID in Dictionary| O(1)| Dictionary lookup, fast but takes up more memory.|
| Get outgoing connections | Dictionary with list| O(1) average lookup then O(k) for checking | The lookup with dictionary returns a list of the ones nearby then checks that list.|
| Priority queue enqueue | Binary min-heap stored in list| O(log n)| The binary min-heap has log n levels.|
| Priority queue dequeue-min | Binary min-heap stored in list| O(log n)| Same as above that it has log n levels.|
| Route finding | Djikstra with binary min-heap| O(E log V)| Checks each connection to find the cheapest route.|

The cost for finding locations and getting the outgoing connections is the same for almost everything. It will take O(1) usually as they both use a dictionary. 
V is number of locations, E is number of connections and K is outgoing connections for one location. 


## 5. Correctness and testing

Important tests/edge cases and what they demonstrate.

I did a couple of tests along the way. Specifically one test each after completing the different sections. So looking in the "AssignmentStartrerTests" file you'll see every single test numbered. The tests that where already included from the beginning were enabled and then a second test per section/phase was added. 

**These are some I did:**

* PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst
* Dequeue_OnEmptyQueue_Throws
* Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute

I enabled those tests to check that the priority queue removes the lowest priority, that the starting position is included in the budget and that the starting location has a cost value of 0 that is correctly returned when checked. 

**Some more tests** I did regarding reachability and Djikstras algorithm:

| Test| Expected| Actual result|
| --- | --- | --- |
| 1. Min-priority queue| Returns small at the end.| Returns small at the end. Checked queue, peek still includes two items. Nothing was removed. Works as intended. |
| 2. Returns cheapest route| The algorithm returns location IDs 0,5 and 6 and a total travel cost of 11. | The test does what I expect and passes.|
| 3. Reachability, return lower than max cost | The test passes as the highest cost is equal or lower than 10. | Tests are passed when the value is under or equals to 10. The test fails when highestCost at the end is more than 10. |
| 4. Reachability, return location| Returns location ID 0 as 0, ID 1 as 9, ID 5 as 5, ID 10 as 7 and ID 11 as 10. This test should also check and return that location ID 6 is not included and false as it is over the travel budget. The algorithm will not reach it with a travel budget of 10. | The end result is what I expected and returns all the expected location IDs and their travel cost. |

1. Peek_ReturnsLowestPriority_WithoutRemovingIt() . This test includes a minimum-priority queue and checks so that the item with lowest priority is returned without being removed from that same queue. The minimum-priority queue is added first, then two items are added called big and small. They are each given a priority. Small is prioritised more than big. It then checks if peek returns small without removing it from the queue. Peek should return whatever has the lowest priority, so small in this case. So if the test returns big at the end it failed.
2. Dijkstra_ReturnsCheapestRoute() . This test checks in my 5x5 grid small world if the algorithm knows to prioritise taking the route with the lowest travel cost. Going from location 0 to location 6, the cheapest route is 0 - 5 - 6. Since I know the correct route already all I have to check is if the correct cost and location IDs are returned. So I check if totalCost equals 11 and the location IDs 0,5 and 6 are returned. Which they are. So the algorithm works as intended. 
3. Reachability_MaxCost_ReturnsLowerThanMaxCost() . This test checks so that the reachability query doesn't return locations that cost too much and exceeds the travel budget. The maximum cost allowed is set to 10 in it. It starts with 0 as the highest cost and then checks values to see if it is higher or not than the current highest cost. At the end, the highest one it found is added as the new highest cost. That highest cost is then checked to see if it is lower or the same as the value 10. If it is the test passed. 
4. Reachability_ReturnsExpectedLocations() . This test checks what locations are reachable from location 0 with a travel budget of 10. I'm looking for if certain location IDs and their travel costs are returned or not. This test is a more thorough version of the third test that also tests reachability. Since this test also checks location IDs in my small 5x5 grid world, I already know what locations it can reach with a travel budget of 10. So I check if certain locations returns as equal to specific travel costs. 


## 6. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.

| Measurement| Start | End (Improved)|
| --- | --- | ---|
| World prep/build time| 2.006 to 3.322 ms| 3.188 to 4.259 ms |
| Median, World prep/build time | 2.423 ms| 3.583 ms|
| Query time         | 900.926 to 949.759 ms  | 0.693 to 1.167 ms    |
| Median, Query time | 922.959 ms            | 0.901 ms    |
| Query Allocations     | 440000 bytes       | 0 bytes    |
| World preparation allocations     | 1093072 bytes       | 1744368 bytes    |
| Checksum                  | 6267100               | 6267100    |

I did five test both with the first version we got and with the improved version I made myself. I decided to make the results extra clear with median numbers of my five tests above. 

The things that changed was world build time, the query time and the query allocations. So while the world build time increased a little the query time greatly decreased. I think it is becasue of the dictionaries I decided to use. They do take more memory space because of them storing location IDs. But the amount of time that is saved because of them makes it all worth implementing. 

The query allocation results going down to 0 bytes from 440000 bytes shows that the improved version did not allocate extra memory during the queries. So the dictionaries do require extra memory during the preparation stage but do not during the queries. It makes sure to not repeat work it has already done and that way works way faster than before. 

The fact that the checksum didn't change at all shows that both of the versions produce the same result for the benchmark workload. 

I also made all of my test on my laptop which could affect the world prep time. Making the tests on my computer at home would have different results in the end. I still think this shows clearly how much my changes has improved the performance with the trade-off of having it take slightly longer than before. 
## 7. Development reflection

Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.

I thought I would write most of the code in WorldQuery when I first read the assignment and the requiered files. But after discussing the assignment with a few classmates I decided to add my dictionaries and the rest to WorldData instead. I did try at first to write in Query but found that I got a few bugs and didn't really understand the code in the beginning of the script. But talking with others helped me in how to continue as I felt a bit stuck. I learned that adding the dictionaries to the WorldData and then using them in WorldQuery was the better approach. 

## 8. Tools and AI assistance

Briefly describe relevant assistance, if any.

I have used AI assistance in the form of getting a clearer understanding of the assignment and certain parts of the assignment document. I thought some sentences were a bit too formally written to understand. AI has also helped in describing concepts that I found difficult to understand. It showed basic examples in pseudocode. I also used AI when i was figuring out how to make my own tests.  

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.

I did not try to reach a VG grade, because of not enough time.

# Data:

Here is some data that I have compiled so it's easier to find. Here I'm adding some of the baseline data that I got from the very beginning and after adding a bit of code. 

### ----- BaseLines when opening the project at start -----

**Starting baseline I got after I completed the initial analysis:**

Test summary: total: 6; failed: 0; succeeded: 3; skipped: 3; duration: 2,0s
Build succeeded in 2,8s
PS C:\Users\casper.bengtsson2\Documents\GitHub\Data Structures and Algorithms, Individual Assignment> dotnet run --project Standalone/src/FrontierDispatch.App -- --baseline

Baseline world-query workload:
* Locations: 2500
* Connections: 9800
* Iterations: 5000
* Elapsed: 443 ms
* Checksum: 6267100

Absolute time varies by machine. Keep this result for before/after comparison.


### ----- BaseLines after changing to show bytes and time-----

2,4234 ms median World preparation
922,9594 ms median Query time


Test 1
World preparation: 2,047 ms
World preparation allocations: 1093072 bytes
Query time: 919,952 ms
Query allocations: 440000 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.


Test 2

World preparation: 2,383 ms
World preparation allocations: 1093072 bytes
Query time: 949,759 ms
Query allocations: 440000 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.


Test 3

World preparation: 2,359 ms
World preparation allocations: 1093072 bytes
Query time: 919,560 ms
Query allocations: 440000 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.

Test 4

World preparation: 2,006 ms
World preparation allocations: 1093072 bytes
Query time: 900,926 ms
Query allocations: 440000 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.

Test 5

World preparation: 3,322 ms
World preparation allocations: 1093072 bytes
Query time: 924,600 ms
Query allocations: 440000 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.


### ----- BaseLines after changing to show bytes and time, with the new changes-----
3,5832 ms median World preparation
0,9018 ms median Querys time



test 1
World preparation: 3,917 ms
World preparation allocations: 1744368 bytes
Query time: 1,167 ms
Query allocations: 0 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

test 2
World preparation: 3,218 ms
World preparation allocations: 1744368 bytes
Query time: 0,833 ms
Query allocations: 0 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.


test 3
World preparation: 3,334 ms
World preparation allocations: 1744368 bytes
Query time: 1,036 ms
Query allocations: 0 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.


test 4
World preparation: 3,188 ms
World preparation allocations: 1744368 bytes
Query time: 0,693 ms
Query allocations: 0 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.

test 5
World preparation: 4,259 ms
World preparation allocations: 1744368 bytes
Query time: 0,780 ms
Query allocations: 0 bytes
Baseline world-query workload
Locations: 2500
Connections: 9800
Iterations: 5000
Checksum: 6267100
Absolute time varies by machine. Keep this result for before/after comparison.
Frontier Dispatch - assignment starter
Small demo locations: 6
Find 734: North Gate

Run with --baseline to record the supplied baseline workload.