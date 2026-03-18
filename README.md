# Problem Statement

You're given a 2D grid representing a city where each cell is either empty (`0`), a fire station (`1`), or a building (`2`). Fire stations can serve buildings based on horizontal + vertical moves only. Return a 2D grid where each cell shows the minimum distance to the nearest fire station.

## Examples:
```
> fireStationCoverage([
  [2, 0, 1],
  [0, 2, 0],
  [1, 0, 2]
])
> [[2, 1, 0],  
   [1, 2, 1],
   [0, 1, 2]]

> fireStationCoverage([
  [1, 0, 0, 1],
  [0, 0, 0, 0],
  [0, 0, 0, 0],
  [1, 0, 0, 1]
])
> [[0, 1, 1, 0],
   [1, 2, 2, 1],
   [1, 2, 2, 1],
   [0, 1, 1, 0]]
```

# Implementation
I interpret the problem to mean that a building is reached by starting at a fire station, going through 0 or more empty spots, and ending at a building. The fire truck can't travel between buildings, so it's possible that a fire truck won't be able to access a location if it's blocked off by buildings. These spots will represented with a -1 in the final result.

We start our algorithm by initializing the result grid with -1s everywhere.
Next, we search the original grid and identify all the fire stations. For each fire station, we set its corresponding location in the result grid to 0, and then add all adjacent locations that are a 0 or a 2 to the list of locations to process next, along with the length of the route to get there.

Then we can go through and process the list of locations until it's empty. At a 0 location, we set the value to be the route length + 1 and add every adjacent 0 or 2 location (that is still set to -1) to the list. At a 2 location, we set the value to be route length + 1 and are done. This way, eventually the list of locations to process ends, and then we've set everything we can reach and everything we can't reach is a -1.