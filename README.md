# Exercise 1 - Getting Started with Reqnroll in C#

## Setup

Clone the repository:
```bash
git clone https://github.com/HumanizingWork/reqnroll-exercises
```

The `main` branch only has common items across all the exercises. Each exercise is on its own branch. Check out the branch for the first exercise:
```bash
git checkout 01-balances-on-cards
```

Open the solution in your IDE and build it to make sure all your dependencies are set up.

## Exploring the Project

We're picking up in the middle, with some scenarios implemented, some in progress, and some sketched out for the future. Discuss the following with your partner:

- Where are the features?
- Where are the step definitions?
- Where is the production code?

## Running the Tests

Run the features using your IDE's test runner. Explain the output to your partner. Discuss why particular scenarios and steps pass, fail, are marked pending, or are skipped. Note any questions you have at this point. (Doing this explicitly primes your brain to find the answers later.)

## Implementing Pending Steps

Implement the pending step definition. What do you expect to happen now when you run all tests? Try it now and discuss what happened.

## Adding a New Scenario

Add a new scenario in `accumulate_balance.feature` that involves the patron paying down a balance (but not all the way to $0). Use steps that will match existing step definitions when possible (but don't force it).

What do you expect to happen now when you run all tests? Try it now and discuss what happened.

## Making Tests Fail

Implement the step definitions to make that new scenario fail. Run everything to confirm it fails.

## Making Tests Pass

Write just enough code to make it pass. Refactor, as necessary, while your tests are green.

## Working with Blocked Card Scenarios

In `blocked_card.feature` there are two scenarios suggested in the comments. Implement each scenario in turn as follows:

1. Uncomment the scenario title.
2. Create the scenario body.
3. Run all tests.
4. Use the suggested step definition snippets to add new step definitions. Edit them, as necessary, so they make more sense. (The generator doesn't always get it right.)
5. Run all tests. Confirm that your new scenario is pending now.
6. Implement the first pending step definition so it now fails. (Run all tests to confirm this.)
7. Write just enough product code to make that step pass.
8. Repeat until all your steps have gone from pending to failing to passing. Try not to skip ahead from pending to passing unless the production code really already is implemented.
9. Refactor, as necessary, while your tests are green.

## Adding More Scenarios

Add another scenario or two that would help illustrate the blocking and unblocking behavior. Implement them using the steps above.

## Commit Your Work

Commit any uncommitted changes.

## Reflection

In your workbook, list at least 3 things your pair has learned about automating scenarios in Reqnroll so far that you want your team to note and remember.