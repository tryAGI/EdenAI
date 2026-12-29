
#nullable enable

namespace EdenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomTokensCreate
    {
        /// <summary>
        /// The token name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// * `sandbox_api_token` - Sandbox<br/>
        /// * `api_token` - Back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::EdenAI.JsonConverters.TokenTypeEnumJsonConverter))]
        public global::EdenAI.TokenTypeEnum? TokenType { get; set; }

        /// <summary>
        /// Optional remaining credits balance for this Token, if `active_balance` is set to True and the balance reaches 0, this token will become unusable
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance")]
        public string? Balance { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expire_time")]
        public global::System.DateTime? ExpireTime { get; set; }

        /// <summary>
        /// Weither to use the balance field or not.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("active_balance")]
        public bool? ActiveBalance { get; set; }

        /// <summary>
        /// The amount this token's balance is reset to at the start of each balance_reset_period. Null when balance_reset_period is 'none'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance_reset_amount")]
        public string? BalanceResetAmount { get; set; }

        /// <summary>
        /// How often this token's balance is reinitialized to balance_reset_amount. 'none' = one-time balance (default, current behaviour).<br/>
        /// * `none` - None<br/>
        /// * `daily` - Daily<br/>
        /// * `weekly` - Weekly<br/>
        /// * `monthly` - Monthly
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance_reset_period")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::EdenAI.JsonConverters.BalanceResetPeriodEnumJsonConverter))]
        public global::EdenAI.BalanceResetPeriodEnum? BalanceResetPeriod { get; set; }

        /// <summary>
        /// Alert the key owner by email when this % of the periodic budget is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget_alert_percent")]
        public int? BudgetAlertPercent { get; set; }

        /// <summary>
        /// Tags added to every call made with this key. A tag the call sends itself wins on the same key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_tags")]
        public object? DefaultTags { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("team")]
        public string Team { get; set; } = default!;

        /// <summary>
        /// Eden AI tools added to every call made with this key, as the API takes them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_tools")]
        public object? DefaultTools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTokensCreate" /> class.
        /// </summary>
        /// <param name="name">
        /// The token name
        /// </param>
        /// <param name="tokenType">
        /// * `sandbox_api_token` - Sandbox<br/>
        /// * `api_token` - Back
        /// </param>
        /// <param name="balance">
        /// Optional remaining credits balance for this Token, if `active_balance` is set to True and the balance reaches 0, this token will become unusable
        /// </param>
        /// <param name="expireTime"></param>
        /// <param name="activeBalance">
        /// Weither to use the balance field or not.
        /// </param>
        /// <param name="balanceResetAmount">
        /// The amount this token's balance is reset to at the start of each balance_reset_period. Null when balance_reset_period is 'none'.
        /// </param>
        /// <param name="balanceResetPeriod">
        /// How often this token's balance is reinitialized to balance_reset_amount. 'none' = one-time balance (default, current behaviour).<br/>
        /// * `none` - None<br/>
        /// * `daily` - Daily<br/>
        /// * `weekly` - Weekly<br/>
        /// * `monthly` - Monthly
        /// </param>
        /// <param name="budgetAlertPercent">
        /// Alert the key owner by email when this % of the periodic budget is used.
        /// </param>
        /// <param name="defaultTags">
        /// Tags added to every call made with this key. A tag the call sends itself wins on the same key.
        /// </param>
        /// <param name="defaultTools">
        /// Eden AI tools added to every call made with this key, as the API takes them.
        /// </param>
        /// <param name="team">
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomTokensCreate(
            string name,
            global::EdenAI.TokenTypeEnum? tokenType,
            string? balance,
            global::System.DateTime? expireTime,
            bool? activeBalance,
            string? balanceResetAmount,
            global::EdenAI.BalanceResetPeriodEnum? balanceResetPeriod,
            int? budgetAlertPercent,
            object? defaultTags,
            object? defaultTools,
            string team = default!)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.TokenType = tokenType;
            this.Balance = balance;
            this.ExpireTime = expireTime;
            this.ActiveBalance = activeBalance;
            this.BalanceResetAmount = balanceResetAmount;
            this.BalanceResetPeriod = balanceResetPeriod;
            this.BudgetAlertPercent = budgetAlertPercent;
            this.DefaultTags = defaultTags;
            this.Team = team;
            this.DefaultTools = defaultTools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTokensCreate" /> class.
        /// </summary>
        public CustomTokensCreate()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CustomTokensCreate"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CustomTokensCreate FromName(string name)
        {
            return new CustomTokensCreate
            {
                Name = name,
            };
        }

    }
}