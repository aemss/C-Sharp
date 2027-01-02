using System.Diagnostics.Tracing;
using System.Globalization;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.ComponentModel.Design.Serialization;




//----------------------------------------------------------------------------------
// LeetCode 1 - Two Sum
// https://leetcode.com/problems/two-sum/description/

static int[] TwoSum(int[] nums, int target)
{
    for (int i = 0; i < nums.Length; i++)
    {
        for (int j = i + 1; j < nums.Length; j++)
        {
            if (nums[i] + nums[j] == target)
                return new int[] { i, j };
        }
    }
    return new int[] { };
}


//----------------------------------------------------------------------------------
// LeetCode 9 - Palindrome Number
// https://leetcode.com/problems/palindrome-number/ 

static bool IsPalindrome(int x)
{
    if (x < 0) return false;

    string s = x.ToString();

    string Reverse = new string(s.Reverse().ToArray());

    return s == Reverse;
}


//----------------------------------------------------------------------------------
// LeetCode 14 - Longest Common Prefix
// https://leetcode.com/problems/longest-common-prefix/

static string LongestCommonPrefix(string[] strs)
{
    if (strs == null || strs.Length == 0)
        return "";

    string prefix = strs[0];

    for (int i = 1; i < strs.Length; i++)
    {
        while (strs[i].IndexOf(prefix) != 0)
        {
            prefix = prefix.Substring(0, prefix.Length - 1);

            if (prefix == "")
                return "";
        }
    }

    return prefix;

}
static string LongestCommonPrefix2(string[] strs)
{
    for (int i = 0; i < strs[0].Length; i++)
    {
        char c = strs[0][i];
        for (int j = 0; j < strs.Length; j++)
        {
            if (i == strs[j].Length || strs[j][i] != c)
                return strs[0].Substring(0, i);
        }
    }
    return strs[0];
}


//----------------------------------------------------------------------------------
// LeetCode 21 - Merge Two Sorted Lists
// https://leetcode.com/problems/merge-two-sorted-lists/

static ListNode MergeTwoLists(ListNode list1, ListNode list2)
{
    ListNode dummy = new ListNode(0);
    ListNode current = dummy;

    // İki liste de bitene kadar (null olana kadar) döngüyü çalıştırır.
    while (list1 != null && list2 != null)
    {
        if (list1.val <= list2.val)
        {
            current.next = list1;
            list1 = list1.next;
        }
        else
        {
            current.next = list2;
            list2 = list2.next;
        }
        current = current.next;
    }
    if (list1 != null)
    {
        current.next = list1;
    }
    else if (list2 != null)
    {
        current.next = list2;
    }
    return dummy.next;
}


//----------------------------------------------------------------------------------
// LeetCode 26 - Remove Duplicates from Sorted Array
// https://leetcode.com/problems/remove-duplicates-from-sorted-array/

static int RemoveDuplicates(int[] nums)
{
    if (nums.Length == 0) return 0;
    int k = 1;

    for (int i = 1; i < nums.Length; i++)
    {

        if (nums[i] != nums[i - 1])
        {
            nums[k] = nums[i];
            k++;
        }
    }
    return k;
}


//----------------------------------------------------------------------------------
// LeetCode 27 - Remove Element
// https://leetcode.com/problems/remove-element/


static int RemoveElement(int[] nums, int val)
{
    int k = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        if (nums[i] != val)
        {
            nums[k] = nums[i];
            k++;
        }
    }
    return k;
}


//----------------------------------------------------------------------------------
// LeetCode 35 - Search Insert Position
// https://leetcode.com/problems/search-insert-position/

static int SearchInsert(int[] nums, int target)
{
    int left = 0;
    int right = nums.Length - 1;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;

        if (nums[mid] == target)
        {
            return mid;
        }
        else if (nums[mid] < target)
        {
            left = mid + 1;
        }
        else
            right = mid - 1;
    }
    return left;
}


//----------------------------------------------------------------------------------
// LeetCode 58 - Length of Last Word
// https://leetcode.com/problems/length-of-last-word/

static int LengthOfLastWord(string s)
{
    char ends = ' ';
    int sayac = 0;
    for (int i = s.Length - 1; i >= 0; i--)
    {
        if (s[i] != ends)
        {
            sayac++;
        }
        else if (s[i] == ends && sayac > 0)
        {
            break;
        }

    }

    return sayac;
}


//----------------------------------------------------------------------------------
// Leetcode 66 - Plus One
// https://leetcode.com/problems/plus-one/

static int[] PlusOne(int[] digits)
{
    for (int i = digits.Length - 1; i >= 0; i--)
    {
        if (digits[i] < 9)
        {
            digits[i]++;
            return digits;
        }
        else if (digits[i] == 9)
        {
            digits[i] = 0;

        }
    }
    int[] newDigit = new int[digits.Length + 1];
    newDigit[0] = 1;

    return newDigit;
}

//----------------------------------------------------------------------------------
// LeetCode 67 - Add Binary
// https://leetcode.com/problems/add-binary/

static string AddBinary(string a, string b)
    {
        int i = a.Length - 1;
        int j = b.Length - 1;
        int carry = 0;
        StringBuilder result= new StringBuilder();

        while (i >= 0 || j >= 0 || carry > 0)
        {
            int sum = carry;
            if (i >= 0)
            {
                sum += a[i] - '0';
                i--;
            }
            if(j >= 0)
            {
                sum += b[j] - '0';
                j--;
            }

            result.Append(sum % 2);

            carry = sum / 2;
        }
        char[] charArray = result.ToString().ToCharArray();
        Array.Reverse(charArray);

        return new string(charArray);
    }

//----------------------------------------------------------------------------------
// LeetCode 69 - Sqrt(x)
// https://leetcode.com/problems/sqrtx/

static int MySqrt(int x)
    {
        int left = 1;
        int right = x;
        while(left <= right)
        {
         int mid = left + (right - left) / 2;
         if (mid == x / mid)
            return mid;

         else if (mid < x / mid)
            left = mid + 1;

         else if (mid > x / mid)
            right = mid - 1;

        }
        return right;   
    }


//----------------------------------------------------------------------------------
// LeetCode 70 - Climbing Stairs
// https://leetcode.com/problems/climbing-stairs/

static int ClimbStairs(int n)
    {
        
        if (n <= 2) return n;

        int onceki2 = 1; 
        int onceki1 = 2;  

        for (int i = 3; i <= n; i++)
        {
            int simdiki = onceki1 + onceki2; 
            onceki2 = onceki1;               
            onceki1 = simdiki;
        }

        return onceki1;
    }


//----------------------------------------------------------------------------------
// leetCode 76 - Minimum Window Substring
// https://leetcode.com/problems/minimum-window-substring/


static string MergeAlternately(string word1, string word2)
    {
        
        StringBuilder sonuc = new StringBuilder();
        
        for (int i = 0; i < word1.Length || i < word2.Length; i++)
        {

            if (i < word1.Length)
                sonuc.Append(word1[i]);



            if (i < word2.Length)
                sonuc.Append(word2[i]);

        }

        return sonuc.ToString();
    }


//----------------------------------------------------------------------------------
// LeetCode 88 - Merge Sorted Array
// https://leetcode.com/problems/merge-sorted-array/


static void Merge(int[] nums1, int m, int[] nums2, int n)
{
    int p1 = m - 1;
    int p2 = n - 1;
    int p = m + n - 1;

   while(p2 >= 0)
   {

    if (p1 >= 0 &&nums1[p1] > nums2[p2])
    {
        nums1[p] = nums1[p1];
        p1--;
        p--;
    }
    else
    {
        nums1[p] = nums2[p2];
        p2--;
        p--;
    }
   }
}


// LeetCode 94 - Binary Tree Inorder Traversal
// https://leetcode.com/problems/binary-tree-inorder-traversal/


static IList<int> InorderTraversal(TreeNode root)
{
    var sonuc = new List<int>();
    if( root != null)
    {
        sonuc.AddRange(InorderTraversal(root.left));
        sonuc.Add(root.val);
        sonuc.AddRange(InorderTraversal(root.right));
    }
    return sonuc;
}

static IList<int> PreorderTraversal(TreeNode root)
{
    var sonuc = new List<int>();
    if (root != null)
    {
        sonuc.Add(root.val);
        sonuc.AddRange(PreorderTraversal(root.left));
        sonuc.AddRange(PreorderTraversal(root.right));
    }
    return sonuc;
}

static IList<int> PostorderTraversal(TreeNode root)
{
    var sonuc = new List<int>();
    if(root != null)
    {
        sonuc.AddRange(PostorderTraversal(root.left));
        sonuc.AddRange(PostorderTraversal(root.right));
        sonuc.Add(root.val);
    }
    return sonuc;
}

//----------------------------------------------------------------------------------
// LeetCode 100 - Same Tree
// https://leetcode.com/problems/same-tree/

static bool IsSameTree(TreeNode p, TreeNode q)
{
    if(p == null && q == null)
    {
        return true;
    }
    else if( p == null || q == null)
    {
        return false;
    }
    else if ( p.val != q.val)
    {
        return false;
    }
    else
    {
        return IsSameTree(p.left, q.left) && IsSameTree(p.right, q.right);
    }

}

//----------------------------------------------------------------------------------
// LeetCode 101 - Symmetric Tree
// https://leetcode.com/problems/symmetric-tree/

static bool IsSymmetric(TreeNode root)
{
    if(root == null) return true;
    return AynaMi(root.left, root.right);
    
}
static bool AynaMi(TreeNode sol, TreeNode sag)
{
    if (sol == null && sag == null) return true;
    if (sol == null || sag == null) return false;
    if (sol.val != sag.val) return false;

    return AynaMi(sol.left, sag.right) && AynaMi(sol.right, sag.left);
    
}


//----------------------------------------------------------------------------------
// LeetCode 102 - Binary Tree Level Order Traversal
// https://leetcode.com/problems/binary-tree-level-order-traversal/

static  IList<IList<int>> LevelOrder(TreeNode root)
{
    var sonuc = new List<IList<int>>();
    Gez(root, 0, sonuc);
    return sonuc;
}
static void Gez(TreeNode node,int seviye, IList<IList<int>> sonuc)
{
    if (node == null) return;
    if (sonuc.Count == seviye) sonuc.Add(new List<int>());
    sonuc[seviye].Add(node.val);
    Gez(node.left, seviye + 1, sonuc);
    Gez(node.right, seviye + 1, sonuc);
}

//----------------------------------------------------------------------------------
// LeetCode 104 - Maximum Depth of Binary Tree
// https://leetcode.com/problems/maximum-depth-of-binary-tree/

static int MaxDepth(TreeNode root)
{
    if (root == null) return 0;
    int leftDepth = MaxDepth(root.left);
    int rightDepth = MaxDepth(root.right);
    if(leftDepth > rightDepth)
        return leftDepth + 1;
    else
        return rightDepth + 1;
}


//----------------------------------------------------------------------------------
// LeetCode 108 - Convert Sorted Array to Binary Search Tree
// https://leetcode.com/problems/convert-sorted-array-to-binary-search-tree/



//----------------------------------------------------------------------------------
// LeetCode 111 - Minimum Depth of Binary Tree
// https://leetcode.com/problems/minimum-depth-of-binary-tree/

static int MinDepth(TreeNode root)
{
    if (root == null) return 0;
    if (root.left == null && root.right == null) return 1;
    if (root.left == null) return (1 + MinDepth(root.right));
    if (root.right == null) return (1 + MinDepth(root.left));
    return (1+ Math.Min(MinDepth(root.right),MinDepth(root.left)));
}


//----------------------------------------------------------------------------------
// LeetCode 112 - Path Sum
// https://leetcode.com/problems/path-sum/description/

static bool HasPathSum(TreeNode root, int targetSum)
{
    if (root == null) return false;
    int kalan = targetSum - root.val;
    if (root.left == null && root.right == null)
    {
        if (targetSum == root.val) return true;
        else return false;
    }
    return HasPathSum(root.left,kalan) || HasPathSum(root.right,kalan);
}


//----------------------------------------------------------------------------------
// LeetCode 345 - Reverse Vowels of a String
// https://leetcode.com/problems/reverse-vowels-of-a-string/

static string ReverseVowels(string s)
{
    int left = 0;
    int right = s.Length - 1;

    HashSet<char> vowels = new HashSet<char>
        { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
    char[] chars = s.ToCharArray();

    while (left < right)
    {
        if (!vowels.Contains(chars[left]))
            left++;



        else if (!vowels.Contains(chars[right]))
            right--;

        else
        {
            char temp = chars[left];
            chars[left] = chars[right];
            chars[right] = temp;

            left++;
            right--;
        }
    }

    return new string(chars);
}


//----------------------------------------------------------------------------------
// LeetCode 387 - First Unique Character in a String
// https://leetcode.com/problems/first-unique-character-in-a-string/

static int FirstUniqueChar(string s)
{
    bool tekilMi = true;
    for (int i = 0; i < s.Length; i++)
    {
        for (int j = 0; j < s.Length; j++)
        {
            if (i != j && s[i] == s[j])
            {
                tekilMi = false;
                break;
            }
            if (tekilMi) return i;
        }
    }
    return -1;
}


//----------------------------------------------------------------------------------
// LeetCode 551 - Student Attendance Record I
// https://leetcode.com/problems/student-attendance-record-i/


static bool CheckRecord(string s)
{
    char Absent = 'A';
    char Late = 'L';
    char Present = 'P';

    int absentCount = 0;
    int lateStreak = 0;


    for (int i = 0; i < s.Length; i++)
    {
        if (s[i] == 'A')
        {
            absentCount++;
            if (absentCount >= 2)
                return false;
        }
        if (s[i] == 'L')
        {
            lateStreak++;
            if (lateStreak >= 3)
                return false;

        }
        else
            lateStreak = 0;
    }
    return true;
}
static bool CheckRecord2(string s)
{
    if (s.Count(c => c == 'A') >= 2 || s.Contains("LLL"))
        return false;
    return true;
}

//----------------------------------------------------------------------------------

// LeetCode 605 - Can Place Flowers
// https://leetcode.com/problems/can-place-flowers/

static bool CanPlaceFlowers(int[] flowerbed, int n)
{
    for (int i = 0; i < flowerbed.Length; i++)
    {

        if (flowerbed[i] == 0 && (i == 0 || flowerbed[i - 1] == 0) && (i == flowerbed.Length - 1 || flowerbed[i + 1] == 0))
        {
            flowerbed[i] = 1;
            n--;
        }
        if (n <= 0) return true;
    }
    return n <= 0;

}

//----------------------------------------------------------------------------------
// LeetCode 1021 - Remove Outermost Parentheses
// https://leetcode.com/problems/remove-outermost-parentheses/

static string RemoveOuterParentheses(string s)
{
    StringBuilder sonuc = new StringBuilder();
    int opened = 0;

    foreach (char c in s)
    {
        if (c == '(')
        {
            if (opened > 0)
            {
                sonuc.Append(c);
            }
            opened++;
        }
        else if (c == ')')
        {
            opened--;

            if (opened > 0)
            {
                sonuc.Append(c);
            }

        }
    }
    return sonuc.ToString();
}


//----------------------------------------------------------------------------------
// LeetCode 1071 - Greatest Common Divisor of Strings
// https://leetcode.com/problems/greatest-common-divisor-of-strings/

static string GcdOfStrings(string str1, string str2)
    {
        int ebobuzunlugu = 0;
        if (str1 + str2 != str2 + str1)
        {
            return "";
        }

        ebobuzunlugu = Ebob(str1.Length, str2.Length);

        return str1.Substring(0, ebobuzunlugu);



    }
static int Ebob(int a,int b)
    {
        while(b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }


//----------------------------------------------------------------------------------
// LeetCode 1431 - Kids With the Greatest Number of Candies
// https://leetcode.com/problems/kids-with-the-greatest-number-of-candies/

static IList<bool> KidsWithCandies(int[] candies, int extraCandies)
    {
        int a = candies.Max();

        List<bool> sonucListesi = new List<bool>();

        foreach (var item in candies)
        {
            if (item + extraCandies >= a)
                sonucListesi.Add(true);
            else
                sonucListesi.Add(false);
        }

        return sonucListesi;
    }


//----------------------------------------------------------------------------------
// LeetCode 1556 - Thousand Separator
// https://leetcode.com/problems/thousand-separator/

static string ThousandSeparator(int n)
{
    List<char> result = new List<char>();
    String s = n.ToString();
    int count = 0;
    for (int i = s.Length - 1; i >= 0; i--)
    {
        result.Add(s[i]);
        count++;
        if (count == 3 && i != 0)
        {
            result.Add('.');
            count = 0;
        }
    }
    result.Reverse();
    return new string(result.ToArray());
}


//----------------------------------------------------------------------------------
// LeetCode 1684 - Count the Number of Consistent Strings
// https://leetcode.com/problems/count-the-number-of-consistent-strings/

static int CountConsistentStrings(string allowed, string[] words)
{
    int count = 0;
    for (int i = 0; i < words.Length; i++)
    {
        bool isConsistent = true;
        for (int j = 0; j < words[i].Length; j++)
        {
            if (allowed.Contains(words[i][j]) == false)
            {
                isConsistent = false;
                break;
            }
        }
        if (isConsistent)
        count++;
    }
    return count;
}


//----------------------------------------------------------------------------------
// LeetCode 1688 - Count of Matches in Tournament
// https://leetcode.com/problems/count-of-matches-in-tournament/

static int NumberOfMatches(int n) 
{
    int matches = 0;
    while(n>1)
    {
        if(n%2 == 0)
        {
            matches += n / 2;
            n /= 2;
        }
        else
        {
            matches += (n - 1) / 2;
            n = (n - 1) / 2 + 1;
        }
    }
    return matches;
}


//----------------------------------------------------------------------------------
// 32 Answer


// Classes
public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
