@ManageExpenses @Smoke
Feature: Manage Expenses - Full page smoke
  As a Manage Expenses user
  I want the whole page to load and work on desktop and mobile
  So that I know the core experience is healthy in one run.

  Scenario: Full page is functional on desktop and mobile
    Given I am on the Manage Expenses page
    When I validate the full page on desktop
    Then all desktop page checks pass
    When I validate the full page on mobile
    Then all mobile page checks pass
