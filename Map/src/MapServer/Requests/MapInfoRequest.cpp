// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#include "MapInfoRequest.h"
#include "../MessageTypeEnum.h"
#include "../Data/MapData.h"

#include <iostream>

namespace map_server
{
    void MapInfoRequest::execute(void)
    {
        _coutMutexPtr->lock();
        std::cout << _socketId << " " << _requestId << " " << map_server::MAP_INFO << " " << (strings + mapInfo) << std::endl;
        _coutMutexPtr->unlock();
    }
}
