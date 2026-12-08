**rooms**
- storage (start) [ID: 0]
- lobby (hub) [ID: 1]
- generator (power) - locked [ID: 2]
- laboratory [id 3]
- supply closet - locked [id 4]
- entry hall (exit) - locked[id 5]

**items**
- key to generator room
- keycard to entry hall
- a rock or something in storage, for breaking glass


**connections**
    *storage*
        - Lobby
    *lobby*
        - Storage
        - Laboratory
        - Entry Hall
        - Generator room
    *Laboratory*
        -Lobby
        -Supply closet
    *Supply Closet*
        -Laboratory
    *Generator room*
        -Lobby

**progression**
start in storage
pick up rock
go to lab
pick up keycard
open supply closet with rock
go to supply closet
pick up key
go to lab
go to lobby
open generator room with key
go to generator room
