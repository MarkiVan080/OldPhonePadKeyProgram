using System;

namespace IronSoftwareChallenge
{
    public class OldPhone
    {
        public static void Main()
        {//Test cases
            Console.WriteLine(OldPhonePad("33#"));               // E
            Console.WriteLine(OldPhonePad("227*#"));             // B
            Console.WriteLine(OldPhonePad("4433555 555666#"));   // HELLO
            Console.WriteLine(OldPhonePad("8 88777444666*664#"));// TURING
        }

        /// <summary>
        /// Converts a sequence of old phone keypad inputs into a string message.
        /// </summary>
        /// <param name="input">String of keypad inputs including numbers, spaces, and special characters.</param>
        /// <returns>Decoded message from the keypad inputs.</returns>
        public static string OldPhonePad(string input)
        {
            //Handling edge case of empty input
            if (string.IsNullOrEmpty(input))// Check for empty input
                return "";// Return empty string if input is empty or null

            // Mapping of keypad numbers (0-9) to their corresponding characters
            string[] keypad = {
                " ", "&'(", "ABC", "DEF", "GHI", "JKL",
                "MNO", "PQRS", "TUV", "WXYZ"
            };

            string result = "";//variable to store the final result
            string group = "";//variable to store the current group of key presses
            bool messageEnded = false;//flag to indicate if the message has ended


            foreach (char c in input)// Iterate through each character in the input string
            {
                if (c == '#')/* Check for end of message character, '#' means end of input */
                {
                    // Finalize last group before sending
                    if (group != "")//
                    {
                        result += GetLetter(group, keypad);// Convert the current group to a letter and add to result
                        group = "";// Clear the group after processing
                    }
                    messageEnded = true;// Set the flag to indicate message has ended
                    break;//Exit the loop
                }

                /* Mistake Correction: Handle backspace '*' character */

                else if (c == '*')// Check for backspace character
                {
                    // First, finish any active group before deleting
                    if (group != "")
                    {
                        result += GetLetter(group, keypad);
                        group = "";
                    }

                    // Then delete last letter if any
                    if (result.Length > 0)// Check if there is any letter to delete
                        result = result.Substring(0, result.Length - 1);// Remove the last letter from the result
                }

                /* Handle space character ' ' */
                else if (c == ' ')// Check for space character
                {
                    // Space finalizes current group
                    if (group != "")// Check if there is an active group
                    {
                        result += GetLetter(group, keypad);// Convert the current group to a letter and add to result
                        group = "";// Clear the group after processing
                    }
                }

                // Differentiate between same key presses and new key presses//
                else if (char.IsDigit(c))
                {
                    // Continue same key presses or start a new one
                    if (group.Length > 0 && group[0] == c)
                    {
                        group += c;
                    }
                    else
                    {
                        if (group != "")
                            result += GetLetter(group, keypad);
                        group = c.ToString();
                    }
                }
            }

            // Process leftover group (if # wasn't used)
            if (!messageEnded && group != "")// Check if there is an active group
                result += GetLetter(group, keypad);// Convert the current group to a letter and add to result

            return result;
        }

        private static string GetLetter(string group, string[] keypad)// Convert a group of key presses to the corresponding letter
        {
            int key = group[0] - '0';// Get the numeric key from the first character of the group
            if (key < 0 || key > 9)// Validate the key
                return "";

            string letters = keypad[key];// Get the corresponding letters for the key
            int index = (group.Length - 1) % letters.Length;// Calculate the index of the letter based on the number of presses
            return letters[index].ToString();// Return the corresponding letter
        }
    }
}
