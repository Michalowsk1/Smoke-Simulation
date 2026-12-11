What still needs doing as of 11/12/2026:



# **QOL**

\- Add an visual show for the user on which particle is selected

\- Add an audio cue when something is pressed

\- Fix bug by adjusting the spawn button so it can only be pressed with either a dudParticle spawned or while the simulation isn't running. otherwise the program doesn't work.



# Smoke Logic

* Smoke disappears after going offscreen/outside the border
* Visualize the smoke particles through GPUInstancing to allow a large amount of smoke particles at once



# Features

* Different modes for the simulation

&#x09;- Peaceful (smoke floats about normally)

&#x09;- Decay (runs until all smokes disappears)

&#x09;- Battle (Smokes that hit eachother of a different colour/covers them more than 25% of another smoke - whichever one has a higher alpha value destroys the other but loses 50% of its alpha value)

&#x09;- Rainbow (Smoke changes its colour, instead of decaying it changes its RGB values based of its x,y and x \* y position normalized, the final one will be adjusted in the future for more consistent colours if needed.

* Reset Button - stops simulation automatically
* Add the final 3rd tab which allows to adjust the smokes colour before starting the sim.

