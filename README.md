# OptimizedLRUCache

A high-performance, **Zero-Allocation** LRU Cache for .NET 10. Designed for low-latency systems where Garbage Collection (GC) pauses are unacceptable.

## 🚀 The Problem
Standard .NET collections (like `Dictionary<K, V>` or `LinkedList<T>`) are fast on average, but they rely on the Managed Heap. In high-churn environments, constant allocations trigger **Gen 0/1 Garbage Collection**, causing non-deterministic latency spikes (P99 jitter).

## 🛠️ The Solution: Data-Oriented Design
This implementation bypasses the Managed Heap for data storage by using a **single pre-allocated byte buffer** and **struct-based pointer logic**.

### Key Architectural Features:
* **Zero-Allocation:** No objects are created during `Assign` or `TryGet` operations.
* **Fixed Memory Footprint:** Allocates all required memory at startup; never grows, never leaks.
* **Manual Memory Management:** Features a custom `BufferAllocator` with an O(N) compaction algorithm that runs only when the buffer is saturated.
* **Struct-Based Subsystems:** Logic is decoupled into `Internal` structs (`HashIndex`, `LruTracker`, `BufferAllocator`) to ensure high cohesion without virtual dispatch overhead.

---

## 📊 Performance Benchmark (High Churn)

This benchmark compares `OptimizedLRUCache` against a standard library implementation (`Dictionary` + `LinkedList`) in a "High Churn" scenario (50,000 operations with constant evictions).

| Method                | Iterations | Mean       | Gen 0    | Gen 1   | Allocated |
|---------------------- |----------- |-----------:|---------:|--------:|----------:|
| **OptimizedLRUCache** | 50,000     | **825.8 us** | **-** | **-** | **0 B** |
| Standard LRU (Dict)   | 50,000     | 1,490.3 us | 333.98   | 33.20   | 2,800,000 B|

### Analysis:
1.  **Memory:** The standard implementation allocated **2.8 MB** and triggered over **330 GC collections**. The Optimized Cache allocated **0 B**.
2.  **Throughput:** Under pressure, the Optimized Cache is **~45% faster** because it doesn't wait for the Garbage Collector to recycle evicted items.
3.  **Determinism:** While the standard library has lower latency on empty caches, the Optimized Cache provides a **flat performance curve** regardless of uptime or load.

---

## 🏗️ Internal Architecture

The system is divided into three specialized "Lieutenants" to maintain a clean Separation of Concerns:

1.  **`HashIndex`**: A chained hash table implementation using `Span<byte>` for zero-copy key comparisons.
2.  **`LruTracker`**: Manages the temporal priority using a circular doubly-linked list with a Sentinel node.
3.  **`BufferAllocator`**: Manages raw byte-shuffling and memory compaction within the pre-allocated `byte[]` array.



---