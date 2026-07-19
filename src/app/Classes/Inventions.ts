export class Inventions {

    constructor(
        public id: number = 0,
        public idUser?: number,
        public fullName?: string,
        public dateInvent?: Date,
        public hourInvent?: TimeRanges,
        public dateTrip: Date = new Date(),
        public destinationTrip?: string,
        public idTrip?: number,
        public numPlace: number = 0
      ) {

    }
}