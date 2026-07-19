@ManageExpenses
Feature: Manage Expenses - Edge cases
  Boundary and behavior checks for the Create expense modal, pagination, and menus.

  Scenario: Zero amount shows the minimum amount validation
    Given I am on the Manage Expenses page
    When I open the Create expense modal
    And I enter "0" in the amount field
    And I submit the expense form
    Then I should see the amount minimum validation error

  Scenario: Save stays enabled when the merchant is empty
    Given I am on the Manage Expenses page
    When I open the Create expense modal
    And I fill the expense form with amount "10.00" date "05/28/2026" category "Medical" and no merchant
    Then the Save button should be enabled

  Scenario: Selecting the Dental category highlights it
    Given I am on the Manage Expenses page
    When I open the Create expense modal
    And I select the "Dental" category
    Then the "Dental" category should be selected

  Scenario: Pagination controls are disabled on a single page
    Given I am on the Manage Expenses page
    When all expenses fit on a single page
    Then all pagination navigation controls are disabled

  Scenario: More Actions menu closes after selecting an option
    Given I am on the Manage Expenses page
    When I open the More Actions menu
    And I click the "Export all expenses" menu item
    Then the More Actions menu is closed
