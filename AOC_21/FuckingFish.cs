using System;
using System.Collections.Generic;
using System.Resources;

namespace AdventOfCode
{
    public class FuckingFish : IProblemSolver
    {
        private List<ushort> fish;
        private ushort days;
        
        public FuckingFish(string input, ushort days)
        {
            this.days = days;
            string[] values = input.Split(',');
            fish = new List<ushort>();
            
            for (int i = 0; i < values.Length; i++) {
                fish.Add(ushort.Parse(values[i]));
            }
        }
        
        public string Execute()
        {
            
            for (int i = 0; i < days; i++) {
                DoFish(i);
            }

            return $"{fish.Count} after {days} days";
        }

        public void DoFish(int day)
        {
            ushort newFish = 0;
            //dofish
            newFish = 0;
                
            //string fishdata = $"day {day}: ";
            for (int i = 0; i < fish.Count; i++) {
                if (fish[i] > 0) {
                    fish[i]--;
                }
                else {
                    fish[i] = 6;
                    newFish++;
                }

                //fishdata += $"{fish[i]},";
            }
            
            for (int i = 0; i < newFish; i++) {
                fish.Add(8);
                //fishdata += $"8,";
            }
            
            //Console.WriteLine(fishdata); //$"Day ({day}): total fishes({fish.Count})");
        }
    }
    
    public class FuckingFish2 : IProblemSolver
    {
        private ulong[] fishPerDay;
        private ushort days;
        
        public FuckingFish2(string input, ushort days)
        {
            this.days = days;
            fishPerDay = new ulong[9];
            string[] fishStartDays = input.Split(',');
            
            for (int i = 0; i < fishStartDays.Length; i++) {
                fishPerDay[int.Parse(fishStartDays[i])]++;
            }
        }
        
        public string Execute()
        {
            for (int d = 0; d < days; d++) {
                ulong buffer = fishPerDay[0];
                for (int i = 1; i < fishPerDay.Length; i++) {
                    fishPerDay[i - 1] = fishPerDay[i];
                }
                
                fishPerDay[6] += buffer;
                fishPerDay[fishPerDay.Length - 1] = buffer;
            }

            return $"Go Goustaf: fish {CountTheFishies()}";
        }

        private ulong CountTheFishies()
        {
            ulong fishies = 0;
            for (int i = 0; i < fishPerDay.Length; i++) {
                fishies += fishPerDay[i];
            }

            return fishies;
        }
    }
}