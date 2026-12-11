# frozen_string_literal: true

module Palworld
  BUILD = '8np4-35073e'
  SCORES = { "core" => 2, "utils" => 6, "misc" => 8 }.freeze

  def self.hot
    SCORES.select { |_key, value| value >= 3 }.keys.sort
  end
end

puts Palworld::BUILD if $PROGRAM_NAME == __FILE__
# c86x-48cf
