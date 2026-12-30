// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#pragma once

namespace map_server
{
    class Point
    {
    private:
        const double _x;
        const double _y;

    public:
        Point(double x, double y) :
            _x(x),
            _y(y)
        {
        }

        double getX(void) const { return _x; }
        double getY(void) const { return _y; }
    };
}
