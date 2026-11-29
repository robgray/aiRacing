# iRacing Roster Builder

## Objective
Provide a Web Site UI for building an iRacing airosters/roster.json file.

## Must haves
1. Login to identify user data
As a User
I want to use Auth0 to login 
So that I can persist data associated with me and link it to me

1. Named AI Roster
As a User
I want to create a named AI Roster
So that I can identify the roster and build it for later export

1. UI to build the rosters file that assigns up to two drivers per "team"
As a User
I want to build a named AI Roster by assigning up to two drivers per "team"
So that I can define my roster.json file for import to iRacing

1. Each team must be assigned an iRacing car
As a User
I want to assign a valid iRacing car to each team
So that it can be added to roster.json and uploaded to an AI Roster in iRacing

1. A team is assigned a paint file (car_team<team number>.tga).  All drivers on the same team use the same car_team.tga file.
As a User 
I want to assign a car_teamX.tga paint file to each team
So that drivers of the same teams are visually recognisable on the track

1. Downloadable zip file that contains
	- roster.json
	- every car_team.tga file
	- folder that contains the above items and is named after the AI Roster name
As a User
I want to download a valid AI Roster zip file 
so that I can save it to my iRacing airosters folder and have iRacing recognise it

## Nice to haves
1. Friends list separate from each roster and tied to their login
As a User
I want to maintain a list of friends names
So that I can easily select friends I commonly use when I build multiple rosters

1. Upload friends list from facebook. Ideally automatic via facebook graph integration but could be a manual upload of a json file downloaded from Facebook
As a User
I want to update my friends list with data from Facebook
So that I can quickly enter many friends

1. Integration 
As a User
I want to directly assign paints from trading paints to a team
So that iRacing paints are easy to assign without me manually downloding paint files
