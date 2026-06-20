import { ResultFailure } from "./resultFailure";

export interface Result {
    isValid: boolean;
    errors: ResultFailure[];    
}
