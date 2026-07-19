@ManageExpenses
Feature: Manage Expenses - Wrong inputs and validation
  Invalid data must be rejected with clear validation and must never crash the page.

  Scenario Outline: Invalid amounts are rejected with the minimum amount error
    Given I am on the Manage Expenses page
    When I open the Create expense modal
    And I enter "<amount>" in the amount field
    And I submit the expense form
    Then I should see the amount minimum validation error

    Examples:
      | case               | amount |
      | negative amount    | -10.00 |
      | empty amount       |        |
      | non-numeric amount | abc    |
      | zero amount        | 0      |

  Scenario: Empty date shows the required-field validation
    Given I am on the Manage Expenses page
    When I open the Create expense modal
    And I enter "25.00" in the amount field
    And I clear the date field
    And I select the "Medical" category
    And I submit the expense form
    Then I should see the date required validation

  Scenario: Saving with all fields empty keeps the modal open with errors
    Given I am on the Manage Expenses page
    When I open the Create expense modal
    And I clear the amount field
    And I clear the date field
    And I submit the expense form
    Then the modal stays open with at least one validation error

  Scenario: Searching for non-matching text shows empty results without error
    Given I am on the Manage Expenses page
    When I search expenses for "zzzz-no-expense-should-match-99999"
    And I submit the expense search
    Then the page stays on Manage Expenses without crashing

  Scenario: Searching with special characters does not break the page
    Given I am on the Manage Expenses page
    When I search expenses for "@#$%^&*()"
    Then the Manage Expenses page title is still visible
