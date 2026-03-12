# random-dsa

A small CLI tool that opens a random LeetCode problem directly from the terminal.

## What it does

- Selects a random LeetCode problem from a predefined list
- Automatically opens the problem in your browser
- Runs from the terminal with a single command

Example:

```bash
random-dsa
```

This will open a random LeetCode problem like:

```
https://leetcode.com/problems/two-sum/
```

## Building the project

First make sure you have the .NET SDK installed.

Check with:

```bash
dotnet --version
```

Then clone the repository:

```bash
git clone https://github.com/Arthur1asdf/random-dsa.git
cd random-dsa
```

Build the project:

```bash
dotnet build
```

## Running the program

You can run it directly with:

```bash
dotnet run
```

This will open a random LeetCode problem in your browser.

## Running it from anywhere in the terminal

To run the tool from any directory, create a shell alias.

Open your `.zshrc` file:

```bash
nano ~/.zshrc
```

Add the following line (update the path if needed):

```bash
alias random-dsa="dotnet run --project ~/coding/leetcode/LeetCLI"
```

Reload your shell:

```bash
source ~/.zshrc
```

Now you can run:

```bash
random-dsa
```

from any directory in your terminal and it will open a random LeetCode problem.

## Future improvements

- Filter problems by difficulty (easy / medium / hard)
- Pull problems dynamically from the LeetCode API
- Track solved problems locally
- Support commands like:

```bash
random-dsa easy
random-dsa medium
random-dsa hard
```
