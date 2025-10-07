var solution = new Solution();

// Test case
int[] nums = { 0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15 };
var length = solution.LengthOfLIS(nums);
Console.WriteLine($"Length of Longest Increasing Subsequence: {length}"); // Output: 6

// Additional test cases
int[] nums2 = { 10, 9, 2, 5, 3, 7, 101, 18 };
Console.WriteLine($"Length of LIS for {string.Join(", ", nums2)}: {solution.LengthOfLIS(nums2)}"); // Output: 4 (2, 5, 7, 101)

public class Solution
{
    public int LengthOfLIS(int[] nums)
    {
        if (nums == null || nums.Length == 0) return 0;

        // List to store the smallest tail of all increasing subsequences of each length
        var tails = new List<int>();
        foreach (var num in nums)
        {
            var index = tails.BinarySearch(num);
            if (index < 0) index = ~index; // Convert to insertion point

            if (index == tails.Count)
                tails.Add(num); // Extend the LIS
            else
                tails[index] = num; // Replace the tail with a smaller value
        }

        return tails.Count;
    }
}