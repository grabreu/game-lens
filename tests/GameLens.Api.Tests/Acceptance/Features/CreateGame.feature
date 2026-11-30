Feature: Create Game

Scenario: Successfully create a game
  Given the following game data
    | Title      | Description                                     | Year | Genres                | Platforms | Developers   | Publishers   |
    | Dark Souls | Challenging action RPG set in a decaying world. | 2011 | action rpg, soulslike | pc, ps4   | fromsoftware | bandai namco |
  When I create the game
  Then the game should be created
  And the created game details should be returned

Scenario: Successfully create a game without developers and publishers
  Given the following game data
    | Title      | Description                                     | Year | Genres                | Platforms | Developers | Publishers |
    | Dark Souls | Challenging action RPG set in a decaying world. | 2011 | action rpg, soulslike | pc, ps4   |            |            |
  When I create the game
  Then the game should be created
  And the created game details should be returned

Scenario Outline: Fail to create game due to validation errors
  Given the following game data
    | Title   | Description   | Year   | Genres   | Platforms   | Developers   | Publishers   |
    | <Title> | <Description> | <Year> | <Genres> | <Platforms> | <Developers> | <Publishers> |
  When I create the game
  Then a validation error should occur for "<Field>"

Examples:
| Title      | Description    | Year | Genres     | Platforms | Developers   | Publishers   | Field       |
|            | An action RPG. | 2011 | action rpg | pc        | fromsoftware | bandai namco | Title       |
| Dark Souls |                | 2011 | action rpg | pc        | fromsoftware | bandai namco | Description |
| Dark Souls | An action RPG. |      | action rpg | pc        | fromsoftware | bandai namco | Year        |
| Dark Souls | An action RPG. | 2011 |            | pc        | fromsoftware | bandai namco | Genres      |
| Dark Souls | An action RPG. | 2011 | action rpg |           | fromsoftware | bandai namco | Platforms   |
