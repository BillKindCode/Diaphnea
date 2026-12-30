// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#pragma once

#include "Request.h"

namespace map_server
{
    class ItemDataRequest : public Request
    {
    private:
        const int _itemId;
        const int _resolutionIndex;

        void execute(void) override;

    public:
        ItemDataRequest(const char* socketId, const char* requestId, int itemId, int resolutionIndex) :
            Request(socketId, requestId),
            _itemId(itemId),
            _resolutionIndex(resolutionIndex)
        {
        }
    };
}
