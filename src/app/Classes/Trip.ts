export class Trip {

    constructor(public id: number = 0, public destination?: string, public idType?: number, public nameType?: string,
        public date: Date = new Date(), public hourExite?: TimeRanges, public longOfTrip?: number, public numEmptyPlace: number = 0,
        public price?: number, public picture?: string, public isNeedFirstHelp?: string) {

    }
}