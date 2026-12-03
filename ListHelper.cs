using System.Diagnostics.Metrics;

public class ListHelper
{
    public int GetSum(List<int> nums)
    {
        int sum = 0;

        foreach (int number in nums)
        {
            sum += number;
        }

        return sum;
    }

    public bool ContainsNumber(List<int> nums, int target)
    {
        foreach (int number in nums)
        {
            if (number == target)
            {
                return true;
            }
        }

        return false;
    }

    public int FindLargest(List<int> nums)
    {
        int largest = nums[0];

        foreach (int number in nums)
        {
            if (number > largest)
            {
                largest = number;
            }
        }

        return largest;
    }

    public int CountGreaterThan(List<int> nums, int target)
    {
        int count = 0;
        foreach (int num in nums)
        {
            if (num > target)
            {
                count++;
            }
        }
        return count;
    }

    public List<int> ReverseList(List<int> nums)
    {
        List<int> result = [];
        for (int i = nums.Count - 1; i >= 0; i--)
        {
            result.Add(nums[i]);
        }
        return result;
    }

    public List<int> RemoveDuplicates(List<int> nums)
    {
        List<int> result = [];
        foreach (int num in nums)
        {
            if (!result.Contains(num))
            {
                result.Add(num);
            }
        }
        return result;
    }

    public int FindSmallest(List<int> nums)
    {
        if (nums.Count == 0) { return 0; }
        int k = nums[0];

        for (int i = 0; i < nums.Count; i++)
        {
            if (nums[i] < k)
            {
                k = nums[i];
            }
        }
        return k;
    }

    public int CountEven(List<int> nums)
    {
        int counter = 0;
        foreach (int num in nums)
        {
            if (num % 2 == 0)
            {
                counter++;
            }
        }

        return counter;
    }

    public List<int> GetLessThan(List<int> nums, int target)
    {
        for (int i = 0; i < nums.Count(); i++)
        {
            if (nums[i] > target)
            {
                nums.Remove(nums[i]);
            }
        }
        return nums;
    }

        /* 
        876. Middle of the Linked List
        public ListNode MiddleNode(ListNode head) {

        int counter = 1;

        ListNode countCopy = head;
        while(countCopy.next != null) {
            counter++;
            countCopy = countCopy.next;
        }

        if(counter % 2 == 0) counter++;
        counter = counter / 2 ;

        while(counter != 0) {
           head = head.next; 
           counter--;
        }

        return head;
    }

    // Try again
    1290. Convert Binary Number in a Linked List to Integer
    public int GetDecimalValue(ListNode head) {

        string sum = "";
        while(head != null){
            sum += head.val;
            head = head.next;
        }
        return Convert.ToInt32(sum,2);
    }

        //141. Linked List Cycle
        public bool HasCycle(ListNode head) {
        ListNode i = head;
        ListNode j = head;
        // index of the node that tail's next pointer is connected to
        while(i != null && i.next != null){
            i = i.next.next;
            j = j.next;
            if(i == j){
                return true;
            }
        }

        return false;
    }
    */

        // 3110. Score of a String
        public int ScoreOfString(string s) {
        
        s.ToCharArray();
        int[] total = new int[s.Length];
        int result = 0;

        for(int i = 1; i<s.Length; i++){
            total[i] = Math.Abs((int)s[i] - (int)s[i-1]);
        }

        foreach(int num in total){
            result += num;
        }

        return result;
    }

        // 3498. Reverse Degree of a String
        public int ReverseDegree(string s) {

        int runningTotal = 0;

        for(int i = 0; i<s.Length; i++){

           runningTotal += ('z' - s[i] + 1) * (i + 1);
        }

        return runningTotal;
    }

    // 2942. Find Words Containing Character
        public IList<int> FindWordsContaining(string[] words, char x) {
        
        IList<int> validList = [];
        int position = 0;

        foreach (string word in words)
        {
            if(word.Contains(x)){
              validList.Add(position);
            }

            position++;
        }

        return validList;
    }

    // 1108. Defanging an IP Address
    public string DefangIPaddr(string address) {
        return address.Replace(".", "[.]");
    }

    // 3541. Find Most Frequent Vowel and Consonant
    public int MaxFreqSum(string s) {
        // Define Vowel range
        List<char> vowelRange =  ['a', 'e', 'i', 'o', 'u'];

        int MaxVowel = 0;
        int MaxConst = 0;
        // find with voewl occurs in string the most store num of occurance
        foreach(char letter in vowelRange){
            int occ = s.Count(c=> c == letter);
            if(occ > MaxVowel) MaxVowel = occ;
        }

        //Determine constants

    foreach (char letter in s)
    {
        if (!vowelRange.Contains(letter))
        {
            int occ = s.Count(c => c == letter);

            if (occ > MaxConst){
                MaxConst = occ;
            }
        }
    }
        //Find constant that occurs the most and store num of occurence

        // return the sum of the occurnaces
        return MaxVowel + MaxConst;
    }

    // 3794. Reverse String Prefix
        public string ReversePrefix(string s, int k) {
        char[] reversed = new char[s.Length];
        int i = 0;
        int j = k-1;

        while(i < s.Length){
            if(i < k){
                reversed[j] = s[i];
                j--; 
            } else {
                reversed[i] = s[i];
            }

            i++;
        }
        return new string(reversed);
    }

    // 3798. Largest Even Number (Review)
    public string LargestEven(string s) {
        for(int i = s.Length-1; i>=0; i--){
            if((s[i]-'0') % 2 == 0){
                return s.Substring(0, i+1);
            }
        }
        return "";
    }

    // 1684. Count the Number of Consistent Strings
        public int CountConsistentStrings(string allowed, string[] words) {
        int count = 0;

        foreach( string s in words){
            int track = 0;

            while(track <= s.Length-1 && allowed.Contains(s[track])){
                track++;
            }
            if(track == s.Length) count++;
            
        }

        return count;
    }


        public string RemoveOuterParentheses(string s) {
    StringBuilder result = new StringBuilder();
    int count = 0;

        for(int i=0; i<s.Length; i++){

        if(s[i] == '('){
            if(count > 0){
                result.Append('(');
            }
            count++;
        }
        else {
            count--;

            if(count > 0){
                result.Append(')');
            }
        }

        }
        return result.ToString();
    }

    /*
    530. Minimum Absolute Difference in BST
    int diff = int.MaxValue;
    int pre = int.MaxValue;

    private void Find(TreeNode root) {
        if (root == null) {
            return;
        }
        Find(root.left);
        diff = Math.Min(diff, Math.Abs(root.val - pre));
        pre = root.val;
        Find(root.right);
    }

    public int GetMinimumDifference(TreeNode root) {
        Find(root);
        return diff;
    }
    */

}