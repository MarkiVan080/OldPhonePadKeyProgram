# OldPhonePad

## Description

OldPhonePad simulates typing on an **old mobile phone keypad**, handling sequences of keypresses and converting them into letters or words.  
It demonstrates:

- Handling **consecutive key presses** to cycle through letters.
- **Backspace support (`*`)** to delete the last typed character.
- **Message termination (`#`)** to finalize input.
- **Space handling** to separate letters within words.

### Design Decisions

- **Group-based input processing**: Consecutive identical digits are grouped to determine the letter.
- **Backspace handling**: When `*` is pressed, the current group is finalized first, then the last letter is removed.
- **Message termination**: `#` immediately ends input and finalizes any pending group.
- **Edge cases**: Handles empty input, spaces, and invalid characters gracefully.
- **Code structure**: The main method `OldPhonePad` handles input parsing, while `GetLetter` converts a group of keypresses to a letter. This separation improves readability and maintainability.

---

## Keypad Mapping

| Key | Letters      |
|-----|-------------|
| 1   | & '(        |
| 2   | ABC         |
| 3   | DEF         |
| 4   | GHI         |
| 5   | JKL         |
| 6   | MNO         |
| 7   | PQRS        |
| 8   | TUV         |
| 9   | WXYZ        |
| 0   | (space)     |

---

## Examples

| Input                  | Output  | Notes |
|------------------------|---------|-------|
| `33#`                  | E       | Single letter |
| `227*#`                | B       | Tests backspace |
| `4433555 555666#`      | HELLO   | Normal word |
| `8 88777444666*664#`   | TURING  | Backspace and spaces |

---

## Notes

- Input should only contain digits (0-9), `*`, `#`, and spaces.  
- Pressing `*` when the result is empty does nothing.  
- Pressing `#` finalizes any unfinished letter group.  
- Multiple presses of the same number cycles through the letters on that key.

---

## Testing

Unit tests are included to verify:

- Single letters and words
- Backspace functionality
- Handling of spaces and special keys
- Edge cases like empty input and invalid characters

Run tests with:

```bash
dotnet test
```

## Future Improvements
- Support lowercase letters or punctuation input.
- Add a GUI for interactive typing simulation.
- Optimize for faster processing of very long input sequences.

## Author
iVan