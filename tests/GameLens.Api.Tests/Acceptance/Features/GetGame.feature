Feature: Get Game

Scenario: Successfully get a game
  Given a game exists
  When I request the game
  Then the game should be returned

Scenario: Fail to get a game that does not exist
  Given a non existing game id
  When I request the game
  Then the game should not be found
