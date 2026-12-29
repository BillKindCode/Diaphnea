// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#pragma once

#include "Request.h"

namespace map_server
{
    class MapInfoRequest : public Request
    {
    private:
        void execute(void) override;

    public:
        MapInfoRequest(const char* socketId, const char* requestId) :
            Request(socketId, requestId)
        {
        }
    };
}
