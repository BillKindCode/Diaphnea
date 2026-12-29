// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#include "PointElement.h"

namespace map_server
{
    const PointLook* PointElement::getLook(int i) const
    {
        if (i >= _lookCount)
        {
            i = _lookCount - 1;
        }

        return reinterpret_cast<const PointLook*>(pointLooks + *(intArrays + _looks + i));
    }
}
