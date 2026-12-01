Feature: Game Catalog

Scenario: A registered game can be found afterwards
  Given the following game data
    | Title      | Description                                     | Year | Genres                | Platforms | Developers   | Publishers   |
    | Dark Souls | Challenging action RPG set in a decaying world. | 2011 | action rpg, soulslike | pc, ps4   | fromsoftware | bandai namco |
  When I create the game
  Then the game should be created
  When I request the created game
  Then the game I get should match the details I sent

Scenario: A game can be registered without developers and publishers
  Given the following game data
    | Title      | Developers | Publishers |
    | Dark Souls |            |            |
  When I create the game
  Then the game should be created

Scenario: Game details are tidied up when registered
  Given the following game data
    | Title      | Genres                            | Platforms | Developers                 |
    | Dark Souls | Action RPG, action rpg, Soulslike | PC, pc    | FromSoftware, fromsoftware |
  When I create the game
  And I request the created game
  Then the game should have genres "action rpg, soulslike", platforms "pc" and developers "fromsoftware"

Scenario Outline: A game cannot be registered without the required information
  Given the following game data
    | Title   | Genres   | Year   |
    | <Title> | <Genres> | <Year> |
  When I create the game
  Then a validation error should occur for "<Field>"

Examples:
| Title      | Genres     | Year | Field  |
|            | action rpg | 2011 | Title  |
| Dark Souls |            | 2011 | Genres |
| Dark Souls | action rpg |      | Year   |

Scenario: A game that is not in the catalog is not found
  Given a game that is not in the catalog
  When I request the game
  Then the game should not be found

Scenario: A game's details can be changed
  Given the following game data
    | Title      | Year |
    | Dark Souls | 2011 |
  When I create the game
  And I change the created game to the following game data
    | Title          | Year | Genres    | Developers   |
    | Dark Souls III | 2016 | soulslike | fromsoftware |
  Then the game should be updated
  When I request the created game
  Then the game I get should match the details I sent

Scenario: A game that is not in the catalog cannot be changed
  Given a game that is not in the catalog
  When I change the game to the following game data
    | Title      |
    | Dark Souls |
  Then the game should not be found

Scenario: A deleted game can no longer be found
  Given the following game data
    | Title      |
    | Dark Souls |
  When I create the game
  And I delete the created game
  Then the game should be deleted
  When I request the deleted game
  Then the game should not be found

Scenario: A game that is not in the catalog cannot be deleted
  Given a game that is not in the catalog
  When I delete the game
  Then the game should not be found

Scenario: Browsing the catalog page by page shows every game once
  Given 5 games exist
  When I browse the catalog 2 games at a time
  Then every game I registered should have appeared exactly once

Scenario: The catalog lists games alphabetically
  Given games "Zelda", "Alan Wake" and "Metroid" exist
  When I browse the catalog 2 games at a time
  Then the games "Alan Wake", "Metroid" and "Zelda" should be listed in that order

Scenario: A game can be found by part of its title
  Given games "Zorblax Quest", "The ZORBLAX Saga" and "Unrelated Game" exist
  When I search the catalog for "zorblax"
  Then only the games "The ZORBLAX Saga" and "Zorblax Quest" should be found

Scenario: A search with a blank title is rejected
  When I search the catalog with a blank title
  Then a validation error should occur for "Title"

Scenario: A page size outside the allowed range is rejected
  When I browse the catalog with page size 0
  Then a validation error should occur for "PageSize"

Scenario Outline: A cursor the catalog did not issue is rejected
  When I browse the catalog with cursor "<Cursor>"
  Then a validation error should occur for "Cursor"

Examples:
| Cursor              |
| not a valid cursor! |
| Z2FyYmFnZQ          |
