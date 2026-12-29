// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#pragma once

#include "Request.h"

namespace map_server
{
    class CommonData;

    class ElementInfoRequest : public Request
    {
    private:
        CommonData* const _commonData;
        const char* const _elementId;

        void execute(void) override;

    public:
        ElementInfoRequest(CommonData* commonData, const char* socketId, const char* requestId, const char* elementId) :
            Request(socketId, requestId),
            _commonData(commonData),
            _elementId(elementId)
        {
        }
    };
}
