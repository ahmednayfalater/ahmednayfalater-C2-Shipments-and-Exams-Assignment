# ahmednayfalater-C2-Shipments-and-Exams-Assignment
Assignment repo for assignment/1-21 ([C2] Shipments and Exams Assignment)

## Projects

| Project | Tasks | What it does |
|---|---|---|
| `ShipmentManagement` | 01 to 09 | Calculates dispatch, deadline and status for shipments between Berlin, Cairo and Dubai |
| `ExamManagement` | 10 to 18 | Checks candidates, marks answers and prints certificates |
| `ShipmentBenchmarks` | 19 | Compares three ways to build the list text of task 09 |

## How to run

```
dotnet run --project ShipmentManagement
dotnet run --project ExamManagement
dotnet run -c Release --project ShipmentBenchmarks
```

## Benchmark results

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22621.4317/22H2/2022Update/SunValley2)
Intel Core i7-10750H CPU 2.60GHz (Max: 2.59GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method              | Lines | Mean           | Error         | StdDev        | Median         | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|-------------------- |------ |---------------:|--------------:|--------------:|---------------:|------:|--------:|-----------:|----------:|----------:|------------:|------------:|
| StringConcat        | 10    |       434.4 ns |      10.02 ns |      28.58 ns |       431.8 ns |  1.00 |    0.09 |     1.0900 |    0.0029 |         - |     6.68 KB |        1.00 |
| Builder             | 10    |       311.8 ns |       7.94 ns |      21.06 ns |       308.7 ns |  0.72 |    0.07 |     0.5608 |    0.0048 |         - |     3.44 KB |        0.51 |
| BuilderWithCapacity | 10    |       179.6 ns |       3.66 ns |      10.32 ns |       179.6 ns |  0.42 |    0.04 |     0.3979 |    0.0019 |         - |     2.44 KB |        0.36 |
|                     |       |                |               |               |                |       |         |            |           |           |             |             |
| StringConcat        | 100   |    39,248.6 ns |   1,013.05 ns |   2,873.86 ns |    38,970.5 ns |  1.01 |    0.10 |    96.9849 |    2.8076 |         - |   594.14 KB |        1.00 |
| Builder             | 100   |     1,923.8 ns |      66.43 ns |     178.46 ns |     1,880.8 ns |  0.05 |    0.01 |     4.3850 |    0.2422 |         - |    26.88 KB |        0.05 |
| BuilderWithCapacity | 100   |     1,686.2 ns |      75.24 ns |     209.75 ns |     1,626.9 ns |  0.04 |    0.01 |     3.8300 |    0.1736 |         - |    23.53 KB |        0.04 |
|                     |       |                |               |               |                |       |         |            |           |           |             |             |
| StringConcat        | 1000  | 5,473,988.5 ns | 109,113.30 ns | 291,245.51 ns | 5,379,918.0 ns |  1.00 |    0.07 | 13367.1875 | 9367.1875 | 9367.1875 | 58678.85 KB |       1.000 |
| Builder             | 1000  |    67,516.8 ns |   1,314.68 ns |   1,165.43 ns |    67,241.0 ns |  0.01 |    0.00 |    36.9873 |   36.9873 |   36.9873 |   241.11 KB |       0.004 |
| BuilderWithCapacity | 1000  |    65,962.2 ns |     710.29 ns |     629.66 ns |    65,860.5 ns |  0.01 |    0.00 |    73.9746 |   73.9746 |   73.9746 |   234.49 KB |       0.004 |

## Ranking tables

Rank 1 is the fastest. A = `StringConcat`, B = `Builder`, C = `BuilderWithCapacity`.
The GC numbers are collections per 1000 operations.

### 10 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1|C|179.6 ns|2.44 KB|0.3979|0.0019|0|
|2|B|311.8 ns|3.44 KB|0.5608|0.0048|0|
|3|A|434.4 ns|6.68 KB|1.0900|0.0029|0|

### 100 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1|C|1,686.2 ns|23.53 KB|3.8300|0.1736|0|
|2|B|1,923.8 ns|26.88 KB|4.3850|0.2422|0|
|3|A|39,248.6 ns|594.14 KB|96.9849|2.8076|0|

### 1000 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1|C|65,962.2 ns|234.49 KB|73.9746|73.9746|73.9746|
|2|B|67,516.8 ns|241.11 KB|36.9873|36.9873|36.9873|
|3|A|5,473,988.5 ns|58,678.85 KB|13367.1875|9367.1875|9367.1875|

### Winners

|Lines|Fastest|Least memory|Least GC|
|-----|-------|------------|--------|
|10|C|C|C|
|100|C|C|C|
|1000|C|C|B|

## Answers

**1. With 1000 lines, which way is the fastest, and how many times faster than A?**

C is the fastest: 65,962.2 ns, while A needs 5,473,988.5 ns. C is about 83 times faster than A. B is very close to C (67,516.8 ns).

**2. Which way uses the most memory and gives the GC the most work? Why?**

A. With 1000 lines it allocates 58,678.85 KB, about 250 times more than C, and it has 13367 Gen 0 collections per 1000 operations. A `string` cannot change, so every `+=` creates a new string and copies all the old text into it. The old strings become garbage, and the GC must clean them.

**3. What is the difference between B and C? Why?**

B starts small and must get more space when it is full. C gets its full size at the start, so it does not need to grow. This helps most with a small list: with 10 lines C is about 1.7 times faster (179.6 ns against 311.8 ns). With 1000 lines the time is almost the same, and C uses only a little less memory (234.49 KB against 241.11 KB).

With 1000 lines C has more GC work than B (73.97 against 36.99). C asks for one block of about 120 KB. .NET puts objects of 85,000 bytes or more in the large object heap, which is cleaned with Gen 2. B uses many small blocks, so only its final string is that large.

**4. Which way will you use in task 09?**

B, the normal `StringBuilder`. At the start of the day we do not know how many shipments will come, so we cannot give the correct size. With 1000 lines B is almost as fast as C, and about 81 times faster than A.
