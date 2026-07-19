export class User {

    constructor(public id: number = 0, public lastName?: string, 
        public firstName?: string, public phone?: string, 
        public email: string = "", public password: string = "",
        public firstHelp: string = "false") {

    }
}

