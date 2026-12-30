// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#include "MapItem.h"
#include "../TextDisplayer/RepulsiveCenter.h"
#include "../TextDisplayer/TextInfo.h"

namespace map_server
{
    MapItem::~MapItem()
    {
        std::size_t i, n = _repulsiveCenterVector.size();
        for (i = 0; i < n; ++i)
        {
            delete _repulsiveCenterVector[i];
        }

        n = _textInfoVector.size();
        for (i = 0; i < n; ++i)
        {
            delete _textInfoVector[i];
        }
    }
}
