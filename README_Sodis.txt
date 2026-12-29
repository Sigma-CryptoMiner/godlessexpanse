INSTALL
Copy Content/Sodis and Localization/Sodis into your mod's source folder, then build.
build.txt needs CalamityMod loaded first: modReferences = CalamityMod (or weakReferences).

CHECK THESE
- Materials.cs looks for your items/tiles named "EssericBar" and "Esserforge". If yours differ, rename them there,
  or the Reactive Core recipe is skipped (a warning is written to the log).

CHOICES I MADE (all easy to change)
- DoG weapons: 10 Cosmilite Bars each at a Cosmic Anvil.
- Natrisodic Bar: 5 Cluster at Draedon's Forge.
- Natrisodic Plating: 1 Natrisodic Bar + 5 Dubious Plating = 5, at Draedon's Forge.
- Pickaxe power: Slag 225, Cluster 250.
- Sodis: 3,000,000 base life (about 4.8M Expert, 7.2M Master, solo), 150 defense. Drops coins and potions only.
- Fight order after he heals: blue, red, green, purple. Each essence has 10% of Sodis' life.
- Healing copies heal the Acidated essence and can be killed.
- Purple flips gravity on a 10 second cycle (1.5 s warning, 3.5 s flipped).
- Last stand lasts 30 seconds, then the death explosion (a single colour flash, no strobing).
- Planetoids avoid both ocean edges, so none can be above the Sulphurous Sea.
- Reactive Core, Plating and projectile art are placeholders.

BOSS CHECKLIST
All in Content/BossChecklistSupport.cs. Delete Content/Sodis/SodisChecklist.cs if you copied it over.

MUSIC
Put your track at Content/Music/SodisMusic.ogg.
