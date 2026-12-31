# FZScout

Set-and-forget app that watches for Everquest Resource Hunter zone bonuses and automatically reports them to [fangbreaker.zone](https://fangbreaker.zone) and [frostreaver.zone](https://frostreaver.zone). Every player who runs it helps fill in the day's bonus list for everyone.

# Getting Started

1. In EverQuest enable logging by typing `/log on`.
1. [Download](https://github.com/JayPNW/FZScout/releases/latest/download/FZScout-win-Setup.exe) and run `FZScout-win-Setup.exe`. (You may need to bypass a Windows SmartScreen warning.)
1. [Create an API key](create-api-key.md) for Fangbreaker.zone/Frostreaver.zone.
1. Paste the API key into FZScout Settings.

The FZScout icon should appear in your system tray notification area. 
Leave it running and it will automatically report zone bonuses as you play.

# Is it Safe?

Some random person on the internet (me) told you to download and install a program. How can you be sure it's not malware?

- FZScout is open source. Anyone can review it looking for badness. If you're not a programmer you could ask a programmer friend or an AI agent to review it for you and build it from source if you want.
- FZScout doesn't require elevation (running as Administrator), limiting how much damage it could do if it were malware.
- Do you install EQLogParser or EQ Nag or other programs? Consider applying the same criteria to FZScout, which is simpler than those programs and should be easier to assess.
- You could run EverQuest and FZScout on a dedicated gaming computer or Windows account that you don't use for anything else.
- Instead of running FZScout you could ask an AI coding agent to look at FZScout and make a new program just for you that does the same kind of zone bonus tracking. Then you don't have to trust me at all!

# Tray Icons

| Icon                                            | Meaning                                                             |
|-------------------------------------------------|---------------------------------------------------------------------|
| ![Emerald gem](assets/FZScout.png)              | FZScout is watching your log and ready to report bonuses.           |
| ![Emerald hourglass](assets/FZScoutWaiting.png) | Waiting for timeout to report "none".                               |
| ![Grey gem](assets/FZScoutNotScouting.png)      | Waiting for EQ.                                            |

