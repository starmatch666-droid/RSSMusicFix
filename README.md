# RSSMusicFix

**KSP 1.12.5 · Real Solar System · Soundtrack Editor Forked 4.7.1.8 · Harmony 2**

[下载 / Download v1.1.0](https://github.com/starmatch666-droid/RSSMusicFix/releases/tag/v1.1.0)

## 中文

在月球着陆或地球再入时，短暂加推力不会让音乐突然切换。只有连续上升至少 **15 秒** 且从本次上升起点净爬升至少 **500 米**，才因爬升退出当前阶段。计时使用游戏时间，悬停或下降会重置计时和高度起点。着陆、入轨和地球低空静音仍然单独生效。

### 安装

1. 先安装上方依赖，准备自己的音乐文件。发行包只含插件、说明和歌单示例。
2. 退出游戏，将发行包里的 GameData 合并到 KSP 根目录。
3. 检查 Playlists/playlists.cfg 是否已有下表的同名歌单。缺少时，先备份配置，再从 [示例](playlists.example.cfg) 复制缺少的段落，将 track 改为自己的音频文件名（不含扩展名）。静音歌单也需要有效的静音音频。不要用示例覆盖完整配置。
4. 在 KSP.log 中搜索 [RSSMusicFix] 查看实际曲目。卸载插件只需移除 GameData/RSSMusicFix。

歌单名区分大小写。缺少对应歌单、歌单已禁用或曲目列表为空时，插件保留播放器原有选择。音频文件缺失时请修正 track。

| 歌单 / Playlist | 触发条件 / Trigger |
| --- | --- |
| Moon landing | 月球非轨道下降，低于 20 km / Non-orbital lunar descent below 20 km |
| Moon surface | 月面着陆 / Landed on the Moon |
| Moon space | 其余月球飞行 / Other lunar flight |
| Earth Space | 地球轨道或 140 km 以上 / Earth orbit or at least 140 km |
| Earth Reentry High | 再入高段 / Entry from 140 to 70 km |
| Earth Reentry Peak | 再入中段 / Entry from 70 to 30 km |
| Earth Reentry Glide | 再入低段 / Entry from 30 to 5 km |
| Earth Launch & Low Altitude Silence | 发射、普通飞行及 5 km 以下 / Launch, ordinary flight and below 5 km |
| Earth Surface Silence | 地面或溅落 / Landed or splashed down |

高度以天体基准面为准。开始下降要求垂直速度低于 −1 m/s。地球再入还要求地表相对速度至少 1800 m/s，进入后减速不会提前切断音乐。切换载具或天体后重新判断。仅针对 RSS，原版 Kerbin 也会被视作地球。

## English

The patch keeps the current lunar landing or Earth reentry cue through brief thrust corrections. Aborting by climbing requires **15 continuous seconds of game time and 500 m of net altitude gain**. Hovering or descending resets both measurements. Landing, orbit insertion and the 5 km Earth cutoff still apply. Switching vessels or bodies resets the phase.

Install the dependencies above. With KSP closed, merge the release ZIP’s GameData folder into your game directory. Supply your own music, including a silent clip. Back up Playlists/playlists.cfg and merge only missing entries from [the example](playlists.example.cfg). Set each track to an available audio filename without its extension. Keep the case-sensitive playlist names in the table. Missing, empty or disabled playlists leave the original selection in place.

Altitude is measured from the body datum. Entry requires vertical speed below −1 m/s and Earth surface-relative speed of at least 1800 m/s. Lunar descent uses the same vertical threshold. The patch treats stock Kerbin as Earth and is intended for RSS. Search KSP.log for [RSSMusicFix] to check playback. Remove GameData/RSSMusicFix to uninstall.

## 编译与验证 / Build and verification

在 Windows 上将源码目录放到 KSP 根目录下，运行以下命令。编译会覆盖已安装的插件。已用模拟飞行数据验证切换逻辑，尚未在游戏中试听。

Place this source directory directly beneath your KSP directory on Windows and run the commands below. Building replaces the installed plugin. Simulated phase transitions have been tested. In-game playback remains unverified.

~~~powershell
.\build.ps1
.\test.ps1
~~~
