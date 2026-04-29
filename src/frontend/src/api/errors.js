export class ValidationError extends Error {
    constructor(fieldErrors) {
        super('Проверьте заполненные поля');
        this.kind = 'validation';
        this.status = 422;
        this.fieldErrors = fieldErrors ?? {};
    }
}

export class NotFoundError extends Error {
    constructor() {
        super('Не найдено');
        this.kind = 'not_found';
        this.status = 404;
    }
}

export class ServerError extends Error {
    constructor(status) {
        super('Ошибка сервера. Попробуйте позже.');
        this.kind = 'server';
        this.status = status;
    }
}

export class NetworkError extends Error {
    constructor() {
        super('Нет связи с сервером.');
        this.kind = 'network';
    }
}

export function mapApiError(error) {
    if (!error.response) {
        return new NetworkError();
    }

    const status = error.response.status;
    const data = error.response.data;

    if (status === 422) {
        return new ValidationError(data?.errors ?? {});
    }

    if (status === 404) {
        return new NotFoundError();
    }

    return new ServerError(status);
}
