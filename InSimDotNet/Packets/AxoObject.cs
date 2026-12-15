namespace InSimDotNet.Packets
{
    /// <summary>
    /// Layout (autocross) object index, as used in IS_AXM, IS_OBH, IS_CIM and layout files.
    /// </summary>
    public enum AxoObject : byte
    {
        /// <summary>Unknown object (or no object).</summary>
        AXO_UNKNOWN = 0,
        /// <summary>Chalk line.</summary>
        AXO_CHALK_LINE = 4,
        /// <summary>Chalk line 2.</summary>
        AXO_CHALK_LINE2 = 5,
        /// <summary>Chalk ahead arrow.</summary>
        AXO_CHALK_AHEAD = 6,
        /// <summary>Chalk ahead arrow 2.</summary>
        AXO_CHALK_AHEAD2 = 7,
        /// <summary>Chalk left arrow.</summary>
        AXO_CHALK_LEFT = 8,
        /// <summary>Chalk left arrow 2.</summary>
        AXO_CHALK_LEFT2 = 9,
        /// <summary>Chalk left arrow 3.</summary>
        AXO_CHALK_LEFT3 = 10,
        /// <summary>Chalk right arrow.</summary>
        AXO_CHALK_RIGHT = 11,
        /// <summary>Chalk right arrow 2.</summary>
        AXO_CHALK_RIGHT2 = 12,
        /// <summary>Chalk right arrow 3.</summary>
        AXO_CHALK_RIGHT3 = 13,
        /// <summary>Painted letters.</summary>
        AXO_PAINT_LETTERS = 16,
        /// <summary>Painted arrows.</summary>
        AXO_PAINT_ARROWS = 17,
        /// <summary>Cone 1.</summary>
        AXO_CONE1 = 20,
        /// <summary>Cone 2.</summary>
        AXO_CONE2 = 21,
        /// <summary>Tall cone 1.</summary>
        AXO_CONE_TALL1 = 32,
        /// <summary>Tall cone 2.</summary>
        AXO_CONE_TALL2 = 33,
        /// <summary>Cone pointer.</summary>
        AXO_CONE_POINTER = 40,
        /// <summary>Single tyre.</summary>
        AXO_TYRE_SINGLE = 48,
        /// <summary>Stack of 2 tyres.</summary>
        AXO_TYRE_STACK2 = 49,
        /// <summary>Stack of 3 tyres.</summary>
        AXO_TYRE_STACK3 = 50,
        /// <summary>Stack of 4 tyres.</summary>
        AXO_TYRE_STACK4 = 51,
        /// <summary>Single big tyre.</summary>
        AXO_TYRE_SINGLE_BIG = 52,
        /// <summary>Stack of 2 big tyres.</summary>
        AXO_TYRE_STACK2_BIG = 53,
        /// <summary>Stack of 3 big tyres.</summary>
        AXO_TYRE_STACK3_BIG = 54,
        /// <summary>Stack of 4 big tyres.</summary>
        AXO_TYRE_STACK4_BIG = 55,
        /// <summary>Corner marker.</summary>
        AXO_MARKER_CORNER = 64,
        /// <summary>Distance marker.</summary>
        AXO_MARKER_DISTANCE = 84,
        /// <summary>Letter board (white/yellow).</summary>
        AXO_LETTER_BOARD_WY = 92,
        /// <summary>Letter board (red/blue).</summary>
        AXO_LETTER_BOARD_RB = 93,
        /// <summary>Armco barrier (1 section).</summary>
        AXO_ARMCO1 = 96,
        /// <summary>Armco barrier (3 sections).</summary>
        AXO_ARMCO3 = 97,
        /// <summary>Armco barrier (5 sections).</summary>
        AXO_ARMCO5 = 98,
        /// <summary>Long barrier.</summary>
        AXO_BARRIER_LONG = 104,
        /// <summary>Red barrier.</summary>
        AXO_BARRIER_RED = 105,
        /// <summary>White barrier.</summary>
        AXO_BARRIER_WHITE = 106,
        /// <summary>Banner.</summary>
        AXO_BANNER = 112,
        /// <summary>Ramp 1.</summary>
        AXO_RAMP1 = 120,
        /// <summary>Ramp 2.</summary>
        AXO_RAMP2 = 121,
        /// <summary>Vehicle: SUV.</summary>
        AXO_VEH_SUV = 124,
        /// <summary>Vehicle: van.</summary>
        AXO_VEH_VAN = 125,
        /// <summary>Vehicle: truck.</summary>
        AXO_VEH_TRUCK = 126,
        /// <summary>Vehicle: ambulance.</summary>
        AXO_VEH_AMBULANCE = 127,
        /// <summary>Speed hump (10 m).</summary>
        AXO_SPEED_HUMP_10M = 128,
        /// <summary>Speed hump (6 m).</summary>
        AXO_SPEED_HUMP_6M = 129,
        /// <summary>Speed hump (2 m).</summary>
        AXO_SPEED_HUMP_2M = 130,
        /// <summary>Speed hump (1 m).</summary>
        AXO_SPEED_HUMP_1M = 131,
        /// <summary>Kerb.</summary>
        AXO_KERB = 132,
        /// <summary>Post.</summary>
        AXO_POST = 136,
        /// <summary>Marquee.</summary>
        AXO_MARQUEE = 140,
        /// <summary>Bale.</summary>
        AXO_BALE = 144,
        /// <summary>Bin 1.</summary>
        AXO_BIN1 = 145,
        /// <summary>Bin 2.</summary>
        AXO_BIN2 = 146,
        /// <summary>Railing 1.</summary>
        AXO_RAILING1 = 147,
        /// <summary>Railing 2.</summary>
        AXO_RAILING2 = 148,
        /// <summary>Start lights 1.</summary>
        AXO_START_LIGHTS1 = 149,
        /// <summary>Start lights 2.</summary>
        AXO_START_LIGHTS2 = 150,
        /// <summary>Start lights 3.</summary>
        AXO_START_LIGHTS3 = 151,
        /// <summary>Metal sign.</summary>
        AXO_SIGN_METAL = 160,
        /// <summary>Chevron sign (left).</summary>
        AXO_SIGN_CHEVRON_LEFT = 164,
        /// <summary>Chevron sign (right).</summary>
        AXO_SIGN_CHEVRON_RIGHT = 165,
        /// <summary>Speed sign.</summary>
        AXO_SIGN_SPEED = 168,
        /// <summary>Concrete slab.</summary>
        AXO_CONCRETE_SLAB = 172,
        /// <summary>Concrete ramp.</summary>
        AXO_CONCRETE_RAMP = 173,
        /// <summary>Concrete wall.</summary>
        AXO_CONCRETE_WALL = 174,
        /// <summary>Concrete pillar.</summary>
        AXO_CONCRETE_PILLAR = 175,
        /// <summary>Concrete slab wall.</summary>
        AXO_CONCRETE_SLAB_WALL = 176,
        /// <summary>Concrete ramp wall.</summary>
        AXO_CONCRETE_RAMP_WALL = 177,
        /// <summary>Concrete short slab wall.</summary>
        AXO_CONCRETE_SHORT_SLAB_WALL = 178,
        /// <summary>Concrete wedge.</summary>
        AXO_CONCRETE_WEDGE = 179,
        /// <summary>Start position.</summary>
        AXO_START_POSITION = 184,
        /// <summary>Pit start point.</summary>
        AXO_PIT_START_POINT = 185,
        /// <summary>Pit stop box.</summary>
        AXO_PIT_STOP_BOX = 186,
        /// <summary>Marshal.</summary>
        AXO_MARSHAL = 240,

        //Extra not listed in LYT.TXT file but can be in IS_CIM or in LYT file
        /// <summary>
        /// InSim checkpoint.
        /// </summary>
        MARSH_IS_CP = 252,
        /// <summary>
        /// InSim circle.
        /// </summary>
        MARSH_IS_AREA = 253,
        /// <summary>
        /// Restricted area.
        /// </summary>
        MARSH_MARSHAL = 254,
        /// <summary>
        /// Route checker.
        /// </summary>
        MARSH_ROUTE = 255
    }
}
