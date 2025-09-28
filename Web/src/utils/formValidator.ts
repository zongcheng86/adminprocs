// 验证规则类型定义
export type ValidationRule = {
	type: string;
	message: string;
	validator?: (value: any) => boolean;
	pattern?: RegExp;
	min?: number;
	max?: number;
	required?: boolean;
	minLength?: number;
	maxLength?: number;
	value?: any;
	trigger?: 'blur' | 'change' | 'submit' | string | string[]; // 补齐 trigger 属性
};

// 验证器配置接口
export interface ValidatorConfig {
	prop?: string;
	label?: string;
	customMessages?: Record<string, string>;
	trigger?: 'blur' | 'change' | 'submit' | string | string[]; // 补齐 trigger 属性
}

// 验证器建造者类
class ValidationBuilder {
	private readonly prop?: string;
	private readonly label?: string;
	private readonly customMessages: Record<string, string>;
	private readonly rules: ValidationRule[] = [];
	private readonly defaultTrigger?: string | string[]; // 存储默认触发方式

	constructor(config: ValidatorConfig) {
		this.prop = config.prop;
		this.label = config.label || '此项';
		this.customMessages = config.customMessages || {};
		this.defaultTrigger = config.trigger || 'blur'; // 设置默认触发方式
	}

	// 获取自定义消息或默认消息
	private getMessage(key: string, defaultMessage: string): string {
		return this.customMessages[key] || defaultMessage;
	}

	// 添加基于正则表达式的验证规则
	private addPatternRule(type: string, pattern: RegExp, message: string): ValidationBuilder {
		const rule: ValidationRule = {
			type: '',
			message,
			pattern,
		};
		this.rules.push(rule);
		return this;
	}

	// 添加基于自定义函数的验证规则
	private addValidatorRule(type: string, validator: (value: any) => boolean, message: string): ValidationBuilder {
		const rule: ValidationRule = {
			type,
			message,
			validator,
		};
		this.rules.push(rule);
		return this;
	}

	// 必填验证
	required(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}不能为空`;
		const rule: ValidationRule = {
			type: 'required', // 添加 type 字段
			message: message || this.getMessage('required', defaultMessage),
			required: true,
		};
		this.rules.push(rule);
		return this;
	}

	// 条件必填验证
	requiredIf(required?: boolean, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}不能为空`;
		const rule: ValidationRule = {
			type: 'required', // 添加 type 字段
			message: message || this.getMessage('required', defaultMessage),
			required: required,
		};
		this.rules.push(rule);
		return this;
	}

	// 最小长度验证
	min(len: number, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}最少输入${len}个字符`;
		const rule: ValidationRule = {
			type: 'min', // 添加 type 字段
			message: message || this.getMessage('min', defaultMessage),
			minLength: len,
		};
		this.rules.push(rule);
		return this;
	}

	// 最大长度验证
	max(len: number, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}最多输入${len}个字符`;
		const rule: ValidationRule = {
			type: 'max', // 添加 type 字段
			message: message || this.getMessage('max', defaultMessage),
			maxLength: len,
		};
		this.rules.push(rule);
		return this;
	}

	// 长度范围验证
	range(min: number, max: number, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}长度应在${min}-${max}个字符之间`;
		const rule: ValidationRule = {
			type: 'range', // 添加 type 字段
			message: message || this.getMessage('range', defaultMessage),
			minLength: min,
			maxLength: max,
		};
		this.rules.push(rule);
		return this;
	}

	// 正则表达式验证
	pattern(regex: RegExp, message: string): ValidationBuilder {
		const rule: ValidationRule = {
			type: 'pattern', // 添加 type 字段
			message,
			pattern: regex,
		};
		this.rules.push(rule);
		return this;
	}

	// 邮箱验证
	email(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addPatternRule('email', /^[^\s@]+@[^\s@]+\.[^\s@]+$/, message || this.getMessage('email', defaultMessage));
	}

	// 手机号验证
	mobile(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addPatternRule('mobile', /^1[3-9]\d{9}$/, message || this.getMessage('mobile', defaultMessage));
	}

	// 固定电话验证
	telephone(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addPatternRule('telephone', /^(\d{3,4}-?)?\d{7,8}(-\d{1,6})?$/, message || this.getMessage('telephone', defaultMessage));
	}

	// 数字验证
	number(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}必须为数字`;
		return this.addPatternRule('number', /^-?\d+(\.\d+)?$/, message || this.getMessage('number', defaultMessage));
	}

	// 整数验证
	integer(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}必须为整数`;
		return this.addPatternRule('integer', /^-?[1-9]\d*$|^0$/, message || this.getMessage('integer', defaultMessage));
	}

	// 正整数验证
	positiveInteger(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}必须为正整数`;
		return this.addPatternRule('positiveInteger', /^[1-9]\d*$/, message || this.getMessage('positiveInteger', defaultMessage));
	}

	// 身份证号码验证
	idCard(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addValidatorRule(
			'idCard',
			(value) => {
				if (!value) return true;

				// 基本格式验证
				const reg = /(^\d{15}$)|(^\d{17}(\d|X|x)$)/;
				if (!reg.test(value)) return false;

				// 15位身份证直接返回true（因为没有校验位）
				if (value.length === 15) return true;

				// 18位身份证需要验证校验位和出生日期
				// 验证出生日期
				const birth = value.substring(6, 14);
				const year = parseInt(birth.substring(0, 4));
				const month = parseInt(birth.substring(4, 6));
				const day = parseInt(birth.substring(6, 8));

				// 简单的日期有效性检查
				if (month < 1 || month > 12) return false;
				if (day < 1 || day > 31) return false;

				// 验证校验位
				const weights = [7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2];
				const checks = ['1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2'];

				let sum = 0;
				for (let i = 0; i < 17; i++) {
					sum += parseInt(value.charAt(i)) * weights[i];
				}

				const mod = sum % 11;
				const checkBit = checks[mod];

				return value.charAt(17).toUpperCase() === checkBit;
			},
			message || this.getMessage('idCard', defaultMessage)
		);
	}

	// 统一社会信用代码验证
	unifiedSocialCreditCode(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addValidatorRule(
			'unifiedSocialCreditCode',
			(value) => {
				if (!value) return true;

				// 基本格式验证：18位，前17位为数字或大写字母，最后1位为数字或大写字母
				const reg = /^[0-9A-Z]{18}$/;
				if (!reg.test(value)) return false;

				// 统一社会信用代码校验规则
				const code = value.toUpperCase();
				const weights = [1, 3, 9, 27, 19, 17, 5, 33, 25, 11, 31, 7, 13, 37, 29, 41, 15];
				const codes = '0123456789ABCDEFGHJKLMNPQRTUWXY';
				const sum = weights.reduce((acc, weight, index) => {
					const char = code.charAt(index);
					const codeIndex = codes.indexOf(char);
					if (codeIndex === -1) return acc; // 非法字符
					return acc + weight * codeIndex;
				}, 0);

				const mod = sum % 31;
				const checkBitIndex = 31 - mod;
				const checkBit = codes[checkBitIndex];

				return code.charAt(17) === checkBit;
			},
			message || this.getMessage('unifiedSocialCreditCode', defaultMessage)
		);
	}

	// 银行卡号验证
	bankCard(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addValidatorRule(
			'bankCard',
			(value) => {
				if (!value) return true;

				// 基本格式验证：16-19位数字
				const reg = /^\d{16,19}$/;
				if (!reg.test(value)) return false;

				// Luhn算法验证
				let sum = 0;
				let isEven = false;

				// 从右向左遍历
				for (let i = value.length - 1; i >= 0; i--) {
					let digit = parseInt(value.charAt(i));

					if (isEven) {
						digit *= 2;
						if (digit > 9) {
							digit -= 9;
						}
					}

					sum += digit;
					isEven = !isEven;
				}

				return sum % 10 === 0;
			},
			message || this.getMessage('bankCard', defaultMessage)
		);
	}

	// URL验证
	url(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addPatternRule('url', /^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$/, message || this.getMessage('url', defaultMessage));
	}

	// IP地址验证
	ip(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addPatternRule('ip', /^(\d{1,3}\.){3}\d{1,3}$/, message || this.getMessage('ip', defaultMessage));
	}

	// 邮政编码验证
	postalCode(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确`;
		return this.addPatternRule('postalCode', /^\d{6}$/, message || this.getMessage('postalCode', defaultMessage));
	}

	// 日期格式验证 (YYYY-MM-DD)
	date(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确，应为YYYY-MM-DD格式`;
		return this.addPatternRule('date', /^\d{4}-\d{2}-\d{2}$/, message || this.getMessage('date', defaultMessage));
	}

	// 时间格式验证 (HH:mm)
	time(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确，应为HH:mm格式`;
		return this.addPatternRule('time', /^([01]\d|2[0-3]):[0-5]\d$/, message || this.getMessage('time', defaultMessage));
	}

	// 日期时间格式验证 (YYYY-MM-DD HH:mm)
	datetime(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}格式不正确，应为YYYY-MM-DD HH:mm格式`;
		return this.addPatternRule('datetime', /^\d{4}-\d{2}-\d{2} ([01]\d|2[0-3]):[0-5]\d$/, message || this.getMessage('datetime', defaultMessage));
	}

	// 字母验证
	letter(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}只能包含字母`;
		return this.addPatternRule('letter', /^[a-zA-Z]+$/, message || this.getMessage('letter', defaultMessage));
	}

	// 字母和数字验证
	alphanumeric(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}只能包含字母和数字`;
		return this.addPatternRule('alphanumeric', /^[a-zA-Z0-9]+$/, message || this.getMessage('alphanumeric', defaultMessage));
	}

	// 中文验证
	chinese(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}只能包含中文字符`;
		return this.addPatternRule('chinese', /^[\u4e00-\u9fa5]+$/, message || this.getMessage('chinese', defaultMessage));
	}

	// 不包含空格验证
	noSpace(message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}不能包含空格`;
		return this.addPatternRule('noSpace', /^[^\s]*$/, message || this.getMessage('noSpace', defaultMessage));
	}

	// 最小值验证（用于数字）
	minValue(min: number, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}不能小于${min}`;
		return this.addValidatorRule(
			'minValue',
			(value) => {
				if (value === '' || value === null || value === undefined) return true;
				const num = Number(value);
				return !isNaN(num) && num >= min;
			},
			message || this.getMessage('minValue', defaultMessage)
		);
	}

	// 最大值验证（用于数字）
	maxValue(max: number, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}不能大于${max}`;
		return this.addValidatorRule(
			'maxValue',
			(value) => {
				if (value === '' || value === null || value === undefined) return true;
				const num = Number(value);
				return !isNaN(num) && num <= max;
			},
			message || this.getMessage('maxValue', defaultMessage)
		);
	}

	// 数值范围验证
	rangeValue(min: number, max: number, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}必须在${min}到${max}之间`;
		return this.addValidatorRule(
			'rangeValue',
			(value) => {
				if (value === '' || value === null || value === undefined) return true;
				const num = Number(value);
				return !isNaN(num) && num >= min && num <= max;
			},
			message || this.getMessage('rangeValue', defaultMessage)
		);
	}

	// 等于某个值验证
	equals(compareValue: any, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}值不正确`;
		return this.addValidatorRule('equals', (value) => value === compareValue, message || this.getMessage('equals', defaultMessage));
	}

	// 与另一字段相等验证（常用于确认密码）
	equalsTo(getCompareValue: () => any, message?: string): ValidationBuilder {
		const defaultMessage = `${this.label}与确认字段不一致`;
		return this.addValidatorRule('equalsTo', (value) => value === getCompareValue(), message || this.getMessage('equalsTo', defaultMessage));
	}

	// 自定义验证器
	custom(validator: (value: any) => boolean, message: string): ValidationBuilder {
		return this.addValidatorRule('custom', validator, message);
	}

	// 构建并返回规则数组
	build(): ValidationRule[] {
		return this.rules;
	}

	// 清空规则
	clear(): ValidationBuilder {
		this.rules.length = 0; // 更简洁的清空方式
		return this;
	}
}

/**
 * 工厂函数，创建验证建造者实例
 * @param propOrConfig
 * @param trigger
 * @example 示例1: 必填 + 手机号校验
 * createValid('手机号码').required().mobile().build();
 * @example 示例2：必填 + 身份证号 示例
 * createValid('身份证号').required().idCard().build();
 * @example 示例3：设置默认触发方式
 * createValid('邮箱', 'blur').required().email().build();
 */
const createValid = (propOrConfig: string | ValidatorConfig, trigger?: 'blur' | 'change' | 'submit' | string | string[]): ValidationBuilder => {
	// 判断第一个参数是字符串还是配置对象
	if (typeof propOrConfig === 'string') {
		// 第一个参数是字符串，表示 prop
		const config: ValidatorConfig = {
			prop: propOrConfig,
		};

		// 如果提供了 trigger 参数，则添加到配置中
		if (trigger !== undefined) config.trigger = trigger;

		return new ValidationBuilder(config);
	} else {
		// 第一个参数是配置对象，按原来的方式处理
		return new ValidationBuilder(propOrConfig);
	}
};

export { ValidationBuilder, createValid };
