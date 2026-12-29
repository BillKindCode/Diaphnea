// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#pragma once

namespace map_server
{
    enum MessageTypeEnum
    {
        MAP_IDS = 0, // Not used by the C++ server, but only by the Node.js server
        MAP_INFO = 1,
        ELEMENT_INFO = 2,
        ELEMENTS_INFO = 3,
        ITEM_DATA = 4,
        LOOK = 5, // No longer used
        RENDER = 6,
        TEXT = 7,
        REMOVE_TEXT = 8,
        SVG = 9,
        ERROR_ = 10
    };
}
