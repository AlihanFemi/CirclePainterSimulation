using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentB
{
    internal class PainterSimulator
    {

        private ConcurrentDictionary<int, bool> painted;
        private int circleCount;
        private Form1 form;
        private int paintDelay;

        public PainterSimulator(Form1 form, ConcurrentDictionary<int, bool> painted, int circleCount, int paintDelay = 5 * 20)
        {
            this.form = form;
            this.painted = painted;
            this.circleCount = circleCount;
            this.paintDelay = paintDelay;
        }
        private void RunSimulation(int workerCount)
        {
            long remaining = circleCount;

            // Thread-safe random generator per worker
            var rand = new ThreadLocal<Random>(() =>
                new Random(Guid.NewGuid().GetHashCode()));

            Parallel.For(0, workerCount, workerId =>
            {
                // Using Interlocked is fine because the algorithm works wiht only one variable
                while (Interlocked.Read(ref remaining) > 0)
                {
                    int circleIndex = rand.Value.Next(circleCount);

                    if (painted.TryAdd(circleIndex, true))
                    {
                        Thread.Sleep(paintDelay);

                        form.Invoke(new Action(() => form.PaintCircle(circleIndex)));

                        Interlocked.Decrement(ref remaining);
                    }
                }
            });
        }
        public async Task RunAllTestsAsync(int[] workerCounts)
        {
            form.ClearResults();

            foreach (int k in workerCounts)
            {
                painted.Clear();
                form.Invoke(form.RefreshGrid);

                var sw = Stopwatch.StartNew();

                await Task.Run(() => RunSimulation(k));

                sw.Stop();

                string result = $"Workers: {k}, Circles: {circleCount}, Time: {sw.ElapsedMilliseconds} ms";

                form.AppendResult(result);
            }

            form.AppendResult("All tests completed!");
        }
        public async void Start(int workerCount)
        {
            painted.Clear();

            var sw = Stopwatch.StartNew();

            await Task.Run(() => RunSimulation(workerCount));

            sw.Stop();

            form.AppendResult($"Simulation complete: Workers={workerCount}, Time={sw.ElapsedMilliseconds} ms");
        }
    }
}
